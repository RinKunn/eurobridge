using EuroBridge.Gateway.Models.Common;

namespace EuroBridge.Gateway.Models.Outbox;

public class OutboxMessage : Entity
{
    public OutboxMessage(Guid id, string type, string payload, DateTimeOffset occurredAt)
        : base(id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);

        Type = type;
        Payload = payload;
        OccurredAt = occurredAt;
    }

    protected OutboxMessage()
    {
    }

    public string Type { get; private set; } = null!;

    public string Payload { get; private set; } = null!;

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? PublishedAt { get; private set; }

    public void MarkPublished(DateTimeOffset publishedAt)
    {
        if (PublishedAt is not null)
        {
            throw new InvalidOperationException($"Outbox message {Id} was already published at {PublishedAt:O}.");
        }

        PublishedAt = publishedAt;
    }
}
