using System.Numerics;
using EuroBridge.Gateway.Interfaces.Tokens;
using EuroBridge.Gateway.Models.Chain;

namespace EuroBridge.Gateway.Interfaces.Externals.Ethereum;

/// <summary>
/// Access to an Ethereum JSON-RPC node. Hides the RPC library and signs with the hot wallet key.
/// RPC failures surface as <c>ChainUnavailableException</c>.
/// </summary>
public interface IEthereumProxy
{
    /// <summary>Address of the hot wallet that signs transfers.</summary>
    EthereumAddress HotWalletAddress { get; }

    /// <summary>Reads an ERC-20 balance at the latest block.</summary>
    /// <param name="token">The token.</param>
    /// <param name="owner">Address whose balance is read.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The balance in whole tokens.</returns>
    Task<decimal> GetBalanceAsync(TokenInfo token, EthereumAddress owner, CancellationToken cancellationToken);

    /// <summary>Signs and broadcasts an ERC-20 transfer. Returns as soon as the node accepts it.</summary>
    /// <param name="token">The token.</param>
    /// <param name="recipient">Recipient.</param>
    /// <param name="amount">Amount in whole tokens.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The transaction hash.</returns>
    Task<string> SendTransferAsync(TokenInfo token, EthereumAddress recipient, decimal amount, CancellationToken cancellationToken);

    /// <summary>Reads a transaction receipt.</summary>
    /// <param name="txHash">Transaction hash.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The receipt, or null while the transaction is not in a block.</returns>
    Task<TransactionReceiptInfo?> GetReceiptAsync(string txHash, CancellationToken cancellationToken);

    /// <summary>
    /// Reads the number of the latest finalized block. Under proof of stake a block is finalized about two epochs
    /// (roughly 13 minutes) after it is produced, and can then no longer be reorganised away.
    /// </summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The block number.</returns>
    Task<BigInteger> GetFinalizedBlockNumberAsync(CancellationToken cancellationToken);
}
