using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Interfaces.Balances;
using EuroBridge.Gateway.Interfaces.Externals.Ethereum;
using EuroBridge.Gateway.Interfaces.Tokens;
using EuroBridge.Gateway.Models.Chain;

namespace EuroBridge.Gateway.Service.Balances;

internal sealed class BalanceService(ITokenService tokenService, IEthereumProxy ethereumProxy) : IBalanceService
{
    public async Task<BalanceResult> GetBalanceAsync(string symbol, string address, CancellationToken cancellationToken)
    {
        var token = tokenService.GetToken(symbol);
        var owner = new EthereumAddress(address);
        var balance = await ethereumProxy.GetBalanceAsync(token, owner, cancellationToken);
        return new BalanceResult { Symbol = token.Symbol, Address = owner.Value, Balance = balance };
    }
}
