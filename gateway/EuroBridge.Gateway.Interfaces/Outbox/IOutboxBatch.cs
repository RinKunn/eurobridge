using EuroBridge.Gateway.Models.Outbox;

namespace EuroBridge.Gateway.Interfaces.Outbox;

/// <summary>Outbox messages claimed by one publisher. Disposing without committing releases the claim.</summary>
public interface IOutboxBatch : IAsyncDisposable
{
    /// <summary>The claimed messages, oldest first.</summary>
    IReadOnlyList<OutboxMessage> Messages { get; }

    /// <summary>Saves the messages marked as published and releases the claim.</summary>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the batch is committed.</returns>
    Task CommitAsync(CancellationToken cancellationToken);
}
