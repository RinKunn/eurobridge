using EuroBridge.Gateway.Interfaces.Outbox;
using EuroBridge.Gateway.Repository.Configuration;
using Microsoft.EntityFrameworkCore;

namespace EuroBridge.Gateway.Repository.Repositories;

internal sealed class OutboxRepository(GatewayDbContext context) : IOutboxRepository
{
    public async Task<IOutboxBatch> ClaimPendingAsync(int maxCount, CancellationToken cancellationToken)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // Explicit SQL keeps the locking visible. SKIP LOCKED lets several gateway instances relay side by side:
            // each claims different rows instead of waiting for, or publishing, the rows another one holds.
            var messages = await context.OutboxMessages
                .FromSql($"""
                    SELECT * FROM gateway.outbox_messages
                    WHERE published_at IS NULL
                    ORDER BY occurred_at, id
                    LIMIT {maxCount}
                    FOR UPDATE SKIP LOCKED
                    """)
                .ToListAsync(cancellationToken);
            return new OutboxBatch(context, transaction, messages);
        }
        catch
        {
            await transaction.DisposeAsync();
            throw;
        }
    }
}
