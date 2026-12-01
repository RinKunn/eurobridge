using System.ComponentModel.DataAnnotations;

namespace EuroBridge.Gateway.Repository.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    [Required]
    public required string ConnectionString { get; init; }
}
