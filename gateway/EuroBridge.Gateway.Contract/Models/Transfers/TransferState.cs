namespace EuroBridge.Gateway.Contract.Models.Transfers;

/// <summary>Where a transfer's transaction is on the chain.</summary>
public enum TransferState
{
    /// <summary>Broadcast, but not yet in a block.</summary>
    Pending = 1,

    /// <summary>In a block that is not finalized yet; a chain reorganisation can still remove it.</summary>
    Included = 2,

    /// <summary>In a finalized block; it can no longer be reverted. Only this state may be booked.</summary>
    Finalized = 3,

    /// <summary>Included, but the token contract reverted it (for example a blocklisted address).</summary>
    Failed = 4,
}
