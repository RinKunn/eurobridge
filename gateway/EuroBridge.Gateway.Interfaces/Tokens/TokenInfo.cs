using EuroBridge.Gateway.Models.Chain;

namespace EuroBridge.Gateway.Interfaces.Tokens;

/// <summary>A configured ERC-20 token.</summary>
/// <param name="Symbol">Token symbol, for example <c>EURC</c>.</param>
/// <param name="ContractAddress">Address of the token contract.</param>
/// <param name="Decimals">Number of decimals the token uses on chain.</param>
public sealed record TokenInfo(string Symbol, EthereumAddress ContractAddress, int Decimals);
