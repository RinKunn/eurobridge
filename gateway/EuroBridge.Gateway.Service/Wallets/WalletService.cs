using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Interfaces.Externals.Ethereum;
using EuroBridge.Gateway.Interfaces.Wallets;

namespace EuroBridge.Gateway.Service.Wallets;

internal sealed class WalletService(IEthereumProxy ethereumProxy) : IWalletService
{
    public HotWalletResult GetHotWallet() => new() { Address = ethereumProxy.HotWalletAddress.Value };
}
