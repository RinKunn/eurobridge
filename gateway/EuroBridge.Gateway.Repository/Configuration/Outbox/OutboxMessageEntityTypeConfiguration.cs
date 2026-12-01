using EuroBridge.Gateway.Models.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EuroBridge.Gateway.Repository.Configuration.Outbox;

internal sealed class OutboxMessageEntityTypeConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox_messages");
        builder.HasKey(message => message.Id).HasName("pk_outbox_messages");

        builder.Property(message => message.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(message => message.Type).HasColumnName("type").HasMaxLength(128);
        builder.Property(message => message.Payload).HasColumnName("payload").HasColumnType("jsonb");
        builder.Property(message => message.OccurredAt).HasColumnName("occurred_at");
        builder.Property(message => message.PublishedAt).HasColumnName("published_at");

        // Partial index: the relay only ever looks for unpublished messages, which stay few once delivered.
        builder.HasIndex(message => new { message.OccurredAt, message.Id })
            .HasDatabaseName("ix_outbox_messages_pending")
            .HasFilter("published_at IS NULL");
    }
}
