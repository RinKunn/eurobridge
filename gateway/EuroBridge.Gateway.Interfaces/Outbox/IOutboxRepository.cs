namespace EuroBridge.Gateway.Interfaces.Outbox;

/// <summary>Reads outbox messages that still have to be published.</summary>
public interface IOutboxRepository
{
    /// <summary>
    /// Claims up to <paramref name="maxCount"/> unpublished messages, oldest first. Claimed messages are locked until
    /// the batch is committed or disposed; concurrent claims skip them instead of waiting.
    /// </summary>
    /// <param name="maxCount">Maximum number of messages to claim.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The claimed batch, possibly empty. Dispose it; disposing without committing releases the claim.</returns>
    Task<IOutboxBatch> ClaimPendingAsync(int maxCount, CancellationToken cancellationToken);
}
