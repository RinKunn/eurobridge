namespace EuroBridge.Gateway.Contract.Models.Events;

/// <summary>
/// Published once the gateway has broadcast a transfer (message type <c>transfer.submitted.v1</c>). Delivery is
/// at least once: deduplicate on the message id.
/// </summary>
public sealed class TransferSubmittedEvent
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

    /// <summary>When the gateway broadcast the transaction.</summary>
    public required DateTimeOffset SubmittedAt { get; init; }
}
