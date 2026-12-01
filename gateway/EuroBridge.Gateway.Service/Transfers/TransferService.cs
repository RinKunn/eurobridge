using EuroBridge.Gateway.Contract.Models.Request;
using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Interfaces.Externals.Ethereum;
using EuroBridge.Gateway.Interfaces.Tokens;
using EuroBridge.Gateway.Interfaces.Transfers;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Models.Transfers;
using EuroBridge.Gateway.Service.Converters;
using EuroBridge.Gateway.Service.Exceptions;
using Microsoft.Extensions.Logging;

namespace EuroBridge.Gateway.Service.Transfers;

internal sealed class TransferService(
    ITokenService tokenService,
    ITransferRepository transferRepository,
    IEthereumProxy ethereumProxy,
    TimeProvider timeProvider,
    ILogger<TransferService> logger) : ITransferService
{
    public async Task<SubmitTransferResult> SubmitAsync(
        string idempotencyKey,
        TransferRequest request,
        CancellationToken cancellationToken)
    {
        var token = tokenService.GetToken(request.Symbol);
        EnsureAmountFitsToken(token, request.Amount);

        var candidate = new Transfer(
            Guid.NewGuid(),
            idempotencyKey,
            token.Symbol,
            ethereumProxy.HotWalletAddress,
            new EthereumAddress(request.To),
            request.Amount,
            timeProvider.GetUtcNow());

        // Reserving the key before broadcasting is what stops concurrent retries from sending twice.
        var stored = await transferRepository.GetOrAddAsync(candidate, cancellationToken);
        if (!stored.Equals(candidate))
        {
            return Replay(stored, candidate);
        }

        var submitted = await BroadcastAsync(candidate, token, cancellationToken);
        return new SubmitTransferResult(SubmitOutcome.Created, TransferConverter.ConvertToContractTransfer(submitted));
    }

    public async Task<TransferStatusResult> GetStatusAsync(string txHash, CancellationToken cancellationToken)
    {
        var receipt = await ethereumProxy.GetReceiptAsync(txHash, cancellationToken);
        var state = receipt is null ? TransactionState.Pending : await GetMinedStateAsync(receipt, cancellationToken);
        var transfer = await transferRepository.FindByTxHashAsync(txHash, cancellationToken);

        return new TransferStatusResult
        {
            TxHash = txHash,
            State = TransferConverter.ConvertToContractState(state),
            Transfer = transfer is null ? null : TransferConverter.ConvertToContractTransfer(transfer),
        };
    }

    private static void EnsureAmountFitsToken(TokenInfo token, decimal amount)
    {
        if (decimal.Round(amount, token.Decimals) != amount)
        {
            throw new InvalidTransferException(new Dictionary<string, string[]>
            {
                [nameof(TransferRequest.Amount)] = [$"{token.Symbol} supports at most {token.Decimals} decimals."],
            });
        }
    }

    private static SubmitTransferResult Replay(Transfer existing, Transfer candidate)
    {
        if (!existing.HasSamePayload(candidate.TokenSymbol, candidate.To, candidate.Amount))
        {
            throw new IdempotencyKeyConflictException(existing.IdempotencyKey);
        }

        if (!existing.IsSubmitted)
        {
            throw new TransferInProgressException(existing.IdempotencyKey);
        }

        return new SubmitTransferResult(SubmitOutcome.Replayed, TransferConverter.ConvertToContractTransfer(existing));
    }

    private async Task<TransactionState> GetMinedStateAsync(TransactionReceiptInfo receipt, CancellationToken cancellationToken)
    {
        if (!receipt.Succeeded)
        {
            return TransactionState.Failed;
        }

        var finalizedBlock = await ethereumProxy.GetFinalizedBlockNumberAsync(cancellationToken);
        return receipt.BlockNumber <= finalizedBlock ? TransactionState.Finalized : TransactionState.Included;
    }

    private async Task<Transfer> BroadcastAsync(Transfer transfer, TokenInfo token, CancellationToken cancellationToken)
    {
        string txHash;
        try
        {
            txHash = await ethereumProxy.SendTransferAsync(token, transfer.To, transfer.Amount, cancellationToken);
        }
        catch
        {
            // Frees the key so the client can retry. Known gap: if the node accepted the transaction but the response
            // was lost, the retry sends a second one. The transaction tracker (roadmap) closes this by storing the
            // signed transaction before broadcasting. CancellationToken.None: the cleanup must run even when cancelled.
            await transferRepository.RemoveAsync(transfer, CancellationToken.None);
            throw;
        }

        transfer.MarkSubmitted(txHash, timeProvider.GetUtcNow());
        await transferRepository.UpdateAsync(transfer, cancellationToken);
        logger.LogInformation(
            "Broadcast transfer {TransferId} of {Amount} {Symbol} to {To} as {TxHash}",
            transfer.Id,
            transfer.Amount,
            transfer.TokenSymbol,
            transfer.To.Value,
            txHash);
        return transfer;
    }
}
