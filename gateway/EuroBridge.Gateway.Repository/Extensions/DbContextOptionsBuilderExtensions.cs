using EuroBridge.Gateway.Repository.Configuration;
using Microsoft.EntityFrameworkCore;

namespace EuroBridge.Gateway.Repository.Extensions;

internal static class DbContextOptionsBuilderExtensions
{
    public static TBuilder UseGatewayDatabase<TBuilder>(this TBuilder options, string connectionString)
        where TBuilder : DbContextOptionsBuilder
    {
        // The migrations history table lives in the gateway schema too, so the service owns everything it creates.
        options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history", GatewayDbContext.Schema));
        return options;
    }
}
