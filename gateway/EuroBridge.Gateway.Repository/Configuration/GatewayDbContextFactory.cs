using EuroBridge.Gateway.Repository.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EuroBridge.Gateway.Repository.Configuration;

// Used only by `dotnet ef`. Defaults to the local docker-compose database; set Database__ConnectionString for others.
internal sealed class GatewayDbContextFactory : IDesignTimeDbContextFactory<GatewayDbContext>
{
    private const string _localConnectionString =
        "Host=localhost;Port=5432;Database=eurobridge_gateway;Username=eurobridge;Password=eurobridge";

    public GatewayDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("Database__ConnectionString") ?? _localConnectionString;
        return new GatewayDbContext(new DbContextOptionsBuilder<GatewayDbContext>().UseGatewayDatabase(connectionString).Options);
    }
}
