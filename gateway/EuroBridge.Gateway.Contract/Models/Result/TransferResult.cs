namespace EuroBridge.Gateway.Contract.Models.Result;

/// <summary>A transfer the gateway has broadcast.</summary>
public sealed class TransferResult
{
    /// <summary>The Idempotency-Key the transfer was submitted with.</summary>
    public required string IdempotencyKey { get; init; }

    /// <summary>Token symbol.</summary>
    public required string Symbol { get; init; }

    /// <summary>Sending address (the hot wallet).</summary>
    public required string From { get; init; }

    /// <summary>Recipient address.</summary>
    public required string To { get; init; }

    /// <summary>Amount in whole tokens.</summary>
    public required decimal Amount { get; init; }

    /// <summary>Hash of the broadcast transaction.</summary>
    public required string TxHash { get; init; }

    /// <summary>When the gateway accepted the transfer.</summary>
    public required DateTimeOffset CreatedAt { get; init; }
}
