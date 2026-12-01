using System.ComponentModel.DataAnnotations;

namespace EuroBridge.Gateway.Service.Outbox;

public sealed class OutboxOptions
{
    public const string SectionName = "Outbox";

    [Range(typeof(TimeSpan), "00:00:00.100", "00:10:00")]
    public required TimeSpan PollInterval { get; init; }

    [Range(1, 1000)]
    public required int BatchSize { get; init; }
}
