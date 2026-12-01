using EuroBridge.Gateway.Interfaces.Transfers;
using EuroBridge.Gateway.Models.Transfers;
using EuroBridge.Gateway.Repository.Configuration;
using EuroBridge.Gateway.Repository.Configuration.Transfers;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EuroBridge.Gateway.Repository.Repositories;

internal sealed class TransferRepository(GatewayDbContext context) : ITransferRepository
{
    public async Task<Transfer> GetOrAddAsync(Transfer transfer, CancellationToken cancellationToken)
    {
        var existing = await FindByIdempotencyKeyAsync(transfer.IdempotencyKey, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        context.Transfers.Add(transfer);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return transfer;
        }
        catch (DbUpdateException exception) when (IsIdempotencyKeyViolation(exception))
        {
            // A concurrent request stored the same key between the read and the insert; the unique index decided.
            context.Entry(transfer).State = EntityState.Detached;
            return await FindByIdempotencyKeyAsync(transfer.IdempotencyKey, cancellationToken)
                // The winner's broadcast failed and freed the key in the meantime, so try to take it again.
                ?? await GetOrAddAsync(transfer, cancellationToken);
        }
    }

    public async Task UpdateAsync(Transfer transfer, CancellationToken cancellationToken)
    {
        if (context.Entry(transfer).State == EntityState.Detached)
        {
            context.Transfers.Update(transfer);
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Transfer transfer, CancellationToken cancellationToken)
    {
        context.Transfers.Remove(transfer);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<Transfer?> FindByTxHashAsync(string txHash, CancellationToken cancellationToken) =>
        context.Transfers.AsNoTracking().SingleOrDefaultAsync(transfer => transfer.TxHash == txHash, cancellationToken);

    private static bool IsIdempotencyKeyViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: TransferEntityTypeConfiguration.IdempotencyKeyIndexName,
        };

    private Task<Transfer?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken) =>
        context.Transfers.SingleOrDefaultAsync(transfer => transfer.IdempotencyKey == idempotencyKey, cancellationToken);
}
