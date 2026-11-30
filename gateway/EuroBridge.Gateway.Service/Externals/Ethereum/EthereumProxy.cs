using System.Numerics;
using EuroBridge.Gateway.Interfaces.Externals.Ethereum;
using EuroBridge.Gateway.Interfaces.Tokens;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Service.Exceptions;
using Nethereum.JsonRpc.Client;
using Nethereum.RPC.Eth.DTOs;
using Nethereum.Web3;

namespace EuroBridge.Gateway.Service.Externals.Ethereum;

internal sealed class EthereumProxy(IWeb3 web3) : IEthereumProxy
{
    private const ulong _successStatus = 1;

    public EthereumAddress HotWalletAddress { get; } = new(web3.TransactionManager.Account.Address);

    public async Task<decimal> GetBalanceAsync(TokenInfo token, EthereumAddress owner, CancellationToken cancellationToken)
    {
        var raw = await CallNodeAsync(
            () => web3.Eth.ERC20.GetContractService(token.ContractAddress.Value).BalanceOfQueryAsync(owner.Value),
            cancellationToken);
        return Web3.Convert.FromWei(raw, token.Decimals);
    }

    public Task<string> SendTransferAsync(TokenInfo token, EthereumAddress recipient, decimal amount, CancellationToken cancellationToken) =>
    // todo: no retry. if the node accepted the transaction but the response was lost, a retry would sign it again with the
    // next nonce and pay twice. Safe resubmission needs the stored signed transaction (roadmap: transaction tracker).
        CallNodeAsync(
            () => web3.Eth.ERC20.GetContractService(token.ContractAddress.Value)
                .TransferRequestAsync(recipient.Value, Web3.Convert.ToWei(amount, token.Decimals)),
            cancellationToken);

    public async Task<TransactionReceiptInfo?> GetReceiptAsync(string txHash, CancellationToken cancellationToken)
    {
        var receipt = await CallNodeAsync(
            () => web3.Eth.Transactions.GetTransactionReceipt.SendRequestAsync(txHash),
            cancellationToken);
        return receipt is null
            ? null
            : new TransactionReceiptInfo(receipt.BlockNumber.Value, receipt.Status.Value == _successStatus);
    }

    public async Task<BigInteger> GetFinalizedBlockNumberAsync(CancellationToken cancellationToken)
    {
        var block = await CallNodeAsync(
            () => web3.Eth.Blocks.GetBlockWithTransactionsHashesByNumber.SendRequestAsync(CreateFinalizedBlockParameter()),
            cancellationToken);
        return block.Number.Value;
    }

    // Nethereum 4.29 knows the "finalized" block tag but has no factory method for it.
    private static BlockParameter CreateFinalizedBlockParameter()
    {
        var parameter = new BlockParameter();
        parameter.SetValue(BlockParameter.BlockParameterType.finalized);
        return parameter;
    }

    private static async Task<T> CallNodeAsync<T>(Func<Task<T>> call, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            return await call();
        }
        catch (Exception exception) when (exception is RpcResponseException or RpcClientUnknownException or RpcClientTimeoutException or HttpRequestException)
        {
            throw new ChainUnavailableException(exception);
        }
    }
}
