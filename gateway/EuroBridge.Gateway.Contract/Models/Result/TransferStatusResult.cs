using EuroBridge.Gateway.Contract.Models.Transfers;

namespace EuroBridge.Gateway.Contract.Models.Result;

/// <summary>Chain state of a transaction, plus the gateway's transfer record when the gateway sent it.</summary>
public sealed class TransferStatusResult
{
    /// <summary>The transaction hash that was looked up.</summary>
    public required string TxHash { get; init; }

    /// <summary>Where the transaction is on the chain.</summary>
    public required TransferState State { get; init; }

    /// <summary>The gateway's transfer record, or null when the transaction was not sent by this gateway instance.</summary>
    public TransferResult? Transfer { get; init; }
}
