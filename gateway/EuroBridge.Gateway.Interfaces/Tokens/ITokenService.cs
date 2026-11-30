using EuroBridge.Gateway.Contract.Models.Result;

namespace EuroBridge.Gateway.Interfaces.Tokens;

/// <summary>The tokens the gateway supports. Adding an ERC-20 token is configuration, not code.</summary>
public interface ITokenService
{
    /// <summary>Lists the supported tokens. Tokens configured without a contract address are left out.</summary>
    /// <returns>The supported tokens.</returns>
    IReadOnlyList<TokenResult> GetTokens();

    /// <summary>Finds a supported token by symbol, ignoring case. Throws <c>UnknownTokenException</c> when it is not supported.</summary>
    /// <param name="symbol">Token symbol.</param>
    /// <returns>The token.</returns>
    TokenInfo GetToken(string symbol);
}
