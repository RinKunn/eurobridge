using EuroBridge.Gateway.Interfaces.Outbox;
using EuroBridge.Gateway.Interfaces.Transfers;
using EuroBridge.Gateway.Repository.Configuration;
using EuroBridge.Gateway.Repository.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EuroBridge.Gateway.Repository.Extensions;

public static class StartupExtensions
{
    public static IServiceCollection AddGatewayRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddDbContext<GatewayDbContext>((serviceProvider, options) =>
            options.UseGatewayDatabase(serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value.ConnectionString));
        services.AddHealthChecks().AddDbContextCheck<GatewayDbContext>("database");

        services.AddScoped<ITransferRepository, TransferRepository>();
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        return services;
    }
}
