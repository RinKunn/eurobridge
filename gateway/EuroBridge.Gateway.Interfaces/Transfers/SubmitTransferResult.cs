using EuroBridge.Gateway.Contract.Models.Result;

namespace EuroBridge.Gateway.Interfaces.Transfers;

/// <summary>Outcome of a transfer submission and the resulting transfer.</summary>
/// <param name="Outcome">Whether the transfer was created now or replayed.</param>
/// <param name="Transfer">The broadcast transfer.</param>
public sealed record SubmitTransferResult(SubmitOutcome Outcome, TransferResult Transfer);
