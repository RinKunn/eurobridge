using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Interfaces.Tokens;
using EuroBridge.Gateway.Service.Converters;
using EuroBridge.Gateway.Service.Exceptions;
using EuroBridge.Gateway.Service.Externals.Ethereum;
using Microsoft.Extensions.Options;

namespace EuroBridge.Gateway.Service.Tokens;

internal sealed class TokenService(IOptions<ChainOptions> options) : ITokenService
{
    private readonly Dictionary<string, TokenInfo> _tokensBySymbol = options.Value.Tokens
        .Where(token => !string.IsNullOrWhiteSpace(token.ContractAddress))
        .Select(TokenConverter.ConvertToTokenInfo)
        .ToDictionary(token => token.Symbol, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<TokenResult> GetTokens() => [.. _tokensBySymbol.Values.Select(TokenConverter.ConvertToContractToken)];

    public TokenInfo GetToken(string symbol) =>
        _tokensBySymbol.GetValueOrDefault(symbol) ?? throw new UnknownTokenException(symbol);
}
