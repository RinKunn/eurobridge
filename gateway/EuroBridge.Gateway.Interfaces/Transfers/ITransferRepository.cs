using EuroBridge.Gateway.Models.Transfers;

namespace EuroBridge.Gateway.Interfaces.Transfers;

/// <summary>Stores transfers, keyed by Idempotency-Key and by transaction hash.</summary>
public interface ITransferRepository
{
    /// <summary>
    /// Stores <paramref name="transfer"/> unless a transfer with the same Idempotency-Key exists. Atomic: of two
    /// concurrent calls with the same key, exactly one stores its transfer.
    /// </summary>
    /// <param name="transfer">The transfer to store.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns><paramref name="transfer"/> when it was stored, otherwise the transfer that already had the key.</returns>
    Task<Transfer> GetOrAddAsync(Transfer transfer, CancellationToken cancellationToken);

    /// <summary>Saves changes to a stored transfer.</summary>
    /// <param name="transfer">The changed transfer.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the change is saved.</returns>
    Task UpdateAsync(Transfer transfer, CancellationToken cancellationToken);

    /// <summary>Removes a stored transfer, which frees its Idempotency-Key.</summary>
    /// <param name="transfer">The transfer to remove.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the transfer is removed.</returns>
    Task RemoveAsync(Transfer transfer, CancellationToken cancellationToken);

    /// <summary>Finds a submitted transfer by its transaction hash, ignoring case.</summary>
    /// <param name="txHash">Transaction hash.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The transfer, or null when none was sent with that hash.</returns>
    Task<Transfer?> FindByTxHashAsync(string txHash, CancellationToken cancellationToken);
}
