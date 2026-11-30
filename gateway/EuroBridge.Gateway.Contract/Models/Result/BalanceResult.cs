namespace EuroBridge.Gateway.Contract.Models.Result;

/// <summary>Token balance of an address.</summary>
public sealed class BalanceResult
{
    /// <summary>Token symbol.</summary>
    public required string Symbol { get; init; }

    /// <summary>The address whose balance was read.</summary>
    public required string Address { get; init; }

    /// <summary>Balance in whole tokens, read from the latest block.</summary>
    public required decimal Balance { get; init; }
}
