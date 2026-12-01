using EuroBridge.Gateway.Interfaces.Externals.Ethereum;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Repository.Configuration;
using EuroBridge.Gateway.Service.Outbox;
using EuroBridge.Gateway.TestDataGenerator.Transfers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace EuroBridge.Gateway.Api.Tests;

public sealed class GatewayApiFactory : WebApplicationFactory<Program>
{
    // An in-memory SQLite database lives as long as its connection is open.
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public Mock<IEthereumProxy> EthereumProxy { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        EthereumProxy.Setup(proxy => proxy.HotWalletAddress).Returns(new EthereumAddress(TransferBuilder.HotWallet));

        // Development turns on DI validation at startup, so a missing registration fails every test.
        builder.UseEnvironment("Development");
        builder.UseSetting("Chain:RpcUrl", "http://localhost:8545");
        builder.UseSetting("Chain:HotWalletKey", "not-used-the-proxy-is-mocked");
        builder.UseSetting("Database:ConnectionString", "not-used-replaced-by-sqlite");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEthereumProxy>();
            services.AddSingleton(EthereumProxy.Object);

            services.RemoveAll<DbContextOptions<GatewayDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<GatewayDbContext>>();
            services.AddDbContext<GatewayDbContext>(options => options.UseSqlite(_connection));

            // The relay claims rows with PostgreSQL-only SQL; the integration tests cover it.
            services.Remove(services.Single(descriptor => descriptor.ImplementationType == typeof(OutboxDispatchWorker)));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        _connection.Open();
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<GatewayDbContext>().Database.EnsureCreated();
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _connection.Dispose();
        }

        base.Dispose(disposing);
    }
}
