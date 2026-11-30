using EuroBridge.Gateway.Contract.Models.Request;
using EuroBridge.Gateway.Contract.Models.Result;

namespace EuroBridge.Gateway.Interfaces.Transfers;

/// <summary>Sends token transfers and reports their chain state.</summary>
public interface ITransferService
{
    /// <summary>
    /// Broadcasts a transfer from the hot wallet, at most once per <paramref name="idempotencyKey"/>.
    /// Repeating a request with the same key and payload returns the first transfer without broadcasting again.
    /// </summary>
    /// <param name="idempotencyKey">Client-chosen key that identifies this transfer.</param>
    /// <param name="request">Token, recipient and amount.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>Whether the transfer was created or replayed, and the transfer.</returns>
    Task<SubmitTransferResult> SubmitAsync(string idempotencyKey, TransferRequest request, CancellationToken cancellationToken);

    /// <summary>Reads the chain state of a transaction and the gateway's record of it, if any.</summary>
    /// <param name="txHash">Transaction hash.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The state and the transfer record.</returns>
    Task<TransferStatusResult> GetStatusAsync(string txHash, CancellationToken cancellationToken);
}
