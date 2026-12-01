using EuroBridge.Gateway.Models.Outbox;

namespace EuroBridge.Gateway.Interfaces.Outbox;

/// <summary>Delivers outbox messages to their consumers.</summary>
public interface IOutboxPublisher
{
    /// <summary>Delivers one message. Throws when delivery failed, so the message is retried later.</summary>
    /// <param name="message">The message to deliver.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>A task that completes when the message is delivered.</returns>
    Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken);
}
