using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EuroBridge.Gateway.Service.Outbox;

internal sealed class OutboxDispatchWorker(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    IOptions<OutboxOptions> options,
    ILogger<OutboxDispatchWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var published = await DispatchOnceAsync(stoppingToken);

            // A full batch means more may be waiting, so drain the backlog before sleeping.
            if (published < options.Value.BatchSize)
            {
                await Task.Delay(options.Value.PollInterval, timeProvider, stoppingToken);
            }
        }
    }

    private async Task<int> DispatchOnceAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            return await scope.ServiceProvider.GetRequiredService<OutboxDispatcher>().DispatchBatchAsync(stoppingToken);
        }
        catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
        {
            // Not rethrown: an unhandled exception stops the host, and polling again is already the retry.
            logger.LogError(exception, "Outbox dispatch failed; retrying in {PollInterval}", options.Value.PollInterval);
            return 0;
        }
    }
}
