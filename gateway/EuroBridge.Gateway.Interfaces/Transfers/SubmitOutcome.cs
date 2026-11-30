namespace EuroBridge.Gateway.Interfaces.Transfers;

/// <summary>What happened to a transfer submission.</summary>
public enum SubmitOutcome
{
    /// <summary>The transfer was new and has been broadcast.</summary>
    Created = 1,

    /// <summary>The Idempotency-Key was already used with the same payload; nothing was broadcast again.</summary>
    Replayed = 2,
}
