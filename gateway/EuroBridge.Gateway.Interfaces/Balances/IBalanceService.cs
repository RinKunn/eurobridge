using EuroBridge.Gateway.Contract.Models.Result;

namespace EuroBridge.Gateway.Interfaces.Balances;

/// <summary>Reads token balances from the chain.</summary>
public interface IBalanceService
{
    /// <summary>Reads the balance of <paramref name="address"/> in the given token at the latest block.</summary>
    /// <param name="symbol">Token symbol.</param>
    /// <param name="address">Address to read the balance of.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The balance in whole tokens.</returns>
    Task<BalanceResult> GetBalanceAsync(string symbol, string address, CancellationToken cancellationToken);
}
