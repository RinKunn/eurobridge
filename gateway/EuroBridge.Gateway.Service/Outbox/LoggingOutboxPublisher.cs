using EuroBridge.Gateway.Interfaces.Outbox;
using EuroBridge.Gateway.Models.Outbox;
using Microsoft.Extensions.Logging;

namespace EuroBridge.Gateway.Service.Outbox;

// Stand-in until signed webhooks (roadmap): nothing consumes the events yet, so they are only written to the log.
internal sealed class LoggingOutboxPublisher(ILogger<LoggingOutboxPublisher> logger) : IOutboxPublisher
{
    public Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Published outbox message {MessageId} of type {Type}: {Payload}",
            message.Id,
            message.Type,
            message.Payload);
        return Task.CompletedTask;
    }
}
