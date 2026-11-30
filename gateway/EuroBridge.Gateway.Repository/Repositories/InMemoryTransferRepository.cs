using System.Collections.Concurrent;
using EuroBridge.Gateway.Interfaces.Transfers;
using EuroBridge.Gateway.Models.Transfers;

namespace EuroBridge.Gateway.Repository.Repositories;

// Stopgap until the PostgreSQL store (roadmap item 1): state is lost on restart and not shared between instances.
internal sealed class InMemoryTransferRepository : ITransferRepository
{
    private readonly ConcurrentDictionary<string, Transfer> _byIdempotencyKey = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, Transfer> _byTxHash = new(StringComparer.OrdinalIgnoreCase);

    public Task<Transfer> GetOrAddAsync(Transfer transfer, CancellationToken cancellationToken) =>
        Task.FromResult(_byIdempotencyKey.GetOrAdd(transfer.IdempotencyKey, transfer));

    public Task UpdateAsync(Transfer transfer, CancellationToken cancellationToken)
    {
        if (transfer.TxHash is not null)
        {
            _byTxHash[transfer.TxHash] = transfer;
        }

        return Task.CompletedTask;
    }

    public Task RemoveAsync(Transfer transfer, CancellationToken cancellationToken)
    {
        _byIdempotencyKey.TryRemove(new KeyValuePair<string, Transfer>(transfer.IdempotencyKey, transfer));
        return Task.CompletedTask;
    }

    public Task<Transfer?> FindByTxHashAsync(string txHash, CancellationToken cancellationToken) =>
        Task.FromResult(_byTxHash.GetValueOrDefault(txHash));
}
