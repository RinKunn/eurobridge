namespace EuroBridge.Gateway.Models.Common;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
