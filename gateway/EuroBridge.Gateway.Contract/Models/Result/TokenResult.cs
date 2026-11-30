namespace EuroBridge.Gateway.Contract.Models.Result;

/// <summary>A token the gateway can move.</summary>
public sealed class TokenResult
{
    /// <summary>Token symbol, for example <c>EURC</c>.</summary>
    public required string Symbol { get; init; }

    /// <summary>Address of the token's ERC-20 contract.</summary>
    public required string ContractAddress { get; init; }

    /// <summary>Number of decimals the token uses on chain.</summary>
    public required int Decimals { get; init; }
}
