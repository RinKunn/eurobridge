using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Interfaces.Tokens;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Service.Externals.Ethereum;

namespace EuroBridge.Gateway.Service.Converters;

internal static class TokenConverter
{
    public static TokenInfo ConvertToTokenInfo(TokenOptions options) =>
        new(options.Symbol, new EthereumAddress(options.ContractAddress), options.Decimals);

    public static TokenResult ConvertToContractToken(TokenInfo token) =>
        new()
        {
            Symbol = token.Symbol,
            ContractAddress = token.ContractAddress.Value,
            Decimals = token.Decimals,
        };
}
