using EuroBridge.Gateway.Interfaces.Outbox;
using EuroBridge.Gateway.Models.Outbox;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EuroBridge.Gateway.Service.Outbox;

internal sealed class OutboxDispatcher(
    IOutboxRepository outboxRepository,
    IOutboxPublisher outboxPublisher,
    TimeProvider timeProvider,
    IOptions<OutboxOptions> options,
    ILogger<OutboxDispatcher> logger)
{
    /// <summary>
    /// Publishes one batch of pending messages in order and stops at the first failure, so a message is never
    /// delivered before an older one. Delivery is at least once: if the commit fails after publishing, the messages
    /// are published again.
    /// </summary>
    /// <returns>The number of messages published.</returns>
    public async Task<int> DispatchBatchAsync(CancellationToken cancellationToken)
    {
        await using var batch = await outboxRepository.ClaimPendingAsync(options.Value.BatchSize, cancellationToken);
        var published = 0;
        foreach (var message in batch.Messages)
        {
            if (!await TryPublishAsync(message, cancellationToken))
            {
                break;
            }

            message.MarkPublished(timeProvider.GetUtcNow());
            published++;
        }

        if (published > 0)
        {
            await batch.CommitAsync(cancellationToken);
        }

        return published;
    }

    private async Task<bool> TryPublishAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await outboxPublisher.PublishAsync(message, cancellationToken);
            return true;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Publishing outbox message {MessageId} of type {Type} failed; retrying later", message.Id, message.Type);
            return false;
        }
    }
}
