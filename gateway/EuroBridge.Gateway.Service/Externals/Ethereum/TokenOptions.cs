namespace EuroBridge.Gateway.Service.Externals.Ethereum;

public sealed class TokenOptions
{
    public required string Symbol { get; init; }

    // Empty until the token is deployed; such tokens are skipped.
    public string ContractAddress { get; init; } = string.Empty;

    public required int Decimals { get; init; }
}
