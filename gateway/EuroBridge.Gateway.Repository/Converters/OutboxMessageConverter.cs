using System.Text.Json;
using EuroBridge.Gateway.Contract.Models.Events;
using EuroBridge.Gateway.Models.Common;
using EuroBridge.Gateway.Models.Outbox;
using EuroBridge.Gateway.Models.Transfers;

namespace EuroBridge.Gateway.Repository.Converters;

internal static class OutboxMessageConverter
{
    // Message types are read by consumers and stored in the database: never rename one, add a new version instead.
    public const string TransferSubmittedType = "transfer.submitted.v1";

    public static OutboxMessage ConvertToOutboxMessage(IDomainEvent domainEvent) => domainEvent switch
    {
        TransferSubmittedDomainEvent submitted => Create(TransferSubmittedType, ConvertToContractEvent(submitted), submitted.OccurredAt),
        _ => throw new NotSupportedException($"Domain event {domainEvent.GetType().Name} has no outbox message type."),
    };

    private static TransferSubmittedEvent ConvertToContractEvent(TransferSubmittedDomainEvent submitted) =>
        new()
        {
            IdempotencyKey = submitted.IdempotencyKey,
            Symbol = submitted.TokenSymbol,
            From = submitted.From.Value,
            To = submitted.To.Value,
            Amount = submitted.Amount,
            TxHash = submitted.TxHash,
            SubmittedAt = submitted.OccurredAt,
        };

    private static OutboxMessage Create<TPayload>(string type, TPayload payload, DateTimeOffset occurredAt) =>
        new(Guid.CreateVersion7(occurredAt), type, JsonSerializer.Serialize(payload, JsonSerializerOptions.Web), occurredAt);
}
