using EuroBridge.Gateway.Interfaces.Externals.Ethereum;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.TestDataGenerator.Transfers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EuroBridge.Gateway.Api.Tests;

public sealed class GatewayApiFactory : WebApplicationFactory<Program>
{
    public Mock<IEthereumProxy> EthereumProxy { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        EthereumProxy.Setup(proxy => proxy.HotWalletAddress).Returns(new EthereumAddress(TransferBuilder.HotWallet));

        // Development turns on DI validation at startup, so a missing registration fails every test.
        builder.UseEnvironment("Development");
        builder.UseSetting("Chain:RpcUrl", "http://localhost:8545");
        builder.UseSetting("Chain:HotWalletKey", "not-used-the-proxy-is-mocked");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEthereumProxy>();
            services.AddSingleton(EthereumProxy.Object);
        });
    }
}
