using EuroBridge.Gateway.Interfaces.Balances;
using EuroBridge.Gateway.Interfaces.Externals.Ethereum;
using EuroBridge.Gateway.Interfaces.Outbox;
using EuroBridge.Gateway.Interfaces.Tokens;
using EuroBridge.Gateway.Interfaces.Transfers;
using EuroBridge.Gateway.Interfaces.Wallets;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Service.Balances;
using EuroBridge.Gateway.Service.Externals.Ethereum;
using EuroBridge.Gateway.Service.Outbox;
using EuroBridge.Gateway.Service.Tokens;
using EuroBridge.Gateway.Service.Transfers;
using EuroBridge.Gateway.Service.Wallets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Nethereum.RPC.NonceServices;
using Nethereum.Web3;
using Nethereum.Web3.Accounts;

namespace EuroBridge.Gateway.Service.Extensions;

public static class StartupExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<ITokenService, TokenService>();
        services.AddScoped<IWalletService, WalletService>();
        services.AddScoped<IBalanceService, BalanceService>();
        services.AddScoped<ITransferService, TransferService>();
        return services;
    }

    public static IServiceCollection AddExternalDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ChainOptions>()
            .Bind(configuration.GetSection(ChainOptions.SectionName))
            .ValidateDataAnnotations()
            .Validate(HasValidTokenAddresses, "Every Chain:Tokens entry needs an empty or valid ContractAddress.")
            .ValidateOnStart();

        // Singleton: the Web3 instance holds the account and its in-memory nonce counter, which must be shared.
        services.AddSingleton<IWeb3>(CreateWeb3);
        services.AddSingleton<IEthereumProxy, EthereumProxy>();
        return services;
    }

    public static IServiceCollection AddOutboxDispatcher(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<OutboxOptions>()
            .Bind(configuration.GetSection(OutboxOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IOutboxPublisher, LoggingOutboxPublisher>();
        services.AddScoped<OutboxDispatcher>();
        services.AddHostedService<OutboxDispatchWorker>();
        return services;
    }

    private static bool HasValidTokenAddresses(ChainOptions options) =>
        options.Tokens.All(token => string.IsNullOrEmpty(token.ContractAddress) || EthereumAddress.IsValid(token.ContractAddress));

    private static Web3 CreateWeb3(IServiceProvider serviceProvider)
    {
        var options = serviceProvider.GetRequiredService<IOptions<ChainOptions>>().Value;
        var account = new Account(options.HotWalletKey, options.ChainId);
        var web3 = new Web3(account, options.RpcUrl.AbsoluteUri);

        // Nonces are counted in this process, so only one gateway instance may send. Roadmap: DB-allocated nonces.
        account.NonceService = new InMemoryNonceService(account.Address, web3.Client);
        return web3;
    }
}
