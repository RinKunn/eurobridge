using EuroBridge.Gateway.Contract.Models.Result;

namespace EuroBridge.Gateway.Interfaces.Wallets;

/// <summary>The gateway's own wallets.</summary>
public interface IWalletService
{
    /// <summary>Returns the hot wallet that transfers are sent from.</summary>
    /// <returns>The hot wallet.</returns>
    HotWalletResult GetHotWallet();
}
