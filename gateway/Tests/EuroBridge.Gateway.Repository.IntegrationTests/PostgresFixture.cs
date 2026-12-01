using EuroBridge.Gateway.Repository.Configuration;
using EuroBridge.Gateway.Repository.Extensions;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace EuroBridge.Gateway.Repository.IntegrationTests;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public ValueTask DisposeAsync() => _container.DisposeAsync();

    internal GatewayDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<GatewayDbContext>().UseGatewayDatabase(_container.GetConnectionString()).Options);
}
