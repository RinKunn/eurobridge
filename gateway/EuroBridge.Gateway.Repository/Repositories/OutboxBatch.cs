using EuroBridge.Gateway.Interfaces.Outbox;
using EuroBridge.Gateway.Models.Outbox;
using EuroBridge.Gateway.Repository.Configuration;
using Microsoft.EntityFrameworkCore.Storage;

namespace EuroBridge.Gateway.Repository.Repositories;

internal sealed class OutboxBatch(
    GatewayDbContext context,
    IDbContextTransaction transaction,
    IReadOnlyList<OutboxMessage> messages) : IOutboxBatch
{
    public IReadOnlyList<OutboxMessage> Messages => messages;

    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    // Rolls back when not committed, which releases the row locks.
    public ValueTask DisposeAsync() => transaction.DisposeAsync();
}
