using EuroBridge.Gateway.Interfaces.Transfers;
using EuroBridge.Gateway.Repository.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace EuroBridge.Gateway.Repository.Extensions;

public static class StartupExtensions
{
    public static IServiceCollection AddGatewayRepositories(this IServiceCollection services)
    {
        // Singleton because the in-memory store is the state; becomes scoped with the DbContext.
        services.AddSingleton<ITransferRepository, InMemoryTransferRepository>();
        return services;
    }
}
