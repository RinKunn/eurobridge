using EuroBridge.Gateway.Models.Common;
using EuroBridge.Gateway.Models.Outbox;
using EuroBridge.Gateway.Models.Transfers;
using EuroBridge.Gateway.Repository.Converters;
using Microsoft.EntityFrameworkCore;

namespace EuroBridge.Gateway.Repository.Configuration;

internal sealed class GatewayDbContext(DbContextOptions<GatewayDbContext> options) : DbContext(options)
{
    public const string Schema = "gateway";

    public DbSet<Transfer> Transfers => Set<Transfer>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    /// <summary>
    /// Writes the domain events raised by tracked aggregates to the outbox in the same transaction as the state
    /// change, so a committed change always has its event and a rolled-back one never does.
    /// </summary>
    /// <returns>The number of rows written.</returns>
    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        var aggregates = AggregatesWithEvents();
        var messages = AddOutboxMessages(aggregates);
        try
        {
            var written = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
            ClearDomainEvents(aggregates);
            return written;
        }
        catch
        {
            // Keeps the events on the aggregates and drops their messages, so a retried save doesn't write them twice.
            DetachAll(messages);
            throw;
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GatewayDbContext).Assembly);
    }

    private static void ClearDomainEvents(List<AggregateRoot> aggregates)
    {
        foreach (var aggregate in aggregates)
        {
            aggregate.ClearDomainEvents();
        }
    }

    private List<AggregateRoot> AggregatesWithEvents() =>
        [.. ChangeTracker.Entries<AggregateRoot>()
            .Select(entry => entry.Entity)
            .Where(aggregate => aggregate.DomainEvents.Count > 0)];

    private List<OutboxMessage> AddOutboxMessages(List<AggregateRoot> aggregates)
    {
        List<OutboxMessage> messages =
            [.. aggregates.SelectMany(aggregate => aggregate.DomainEvents).Select(OutboxMessageConverter.ConvertToOutboxMessage)];
        OutboxMessages.AddRange(messages);
        return messages;
    }

    private void DetachAll(List<OutboxMessage> messages)
    {
        foreach (var message in messages)
        {
            Entry(message).State = EntityState.Detached;
        }
    }
}
