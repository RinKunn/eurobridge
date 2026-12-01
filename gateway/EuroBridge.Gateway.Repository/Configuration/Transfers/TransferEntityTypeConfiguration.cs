using System.Diagnostics.CodeAnalysis;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Models.Transfers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EuroBridge.Gateway.Repository.Configuration.Transfers;

internal sealed class TransferEntityTypeConfiguration : IEntityTypeConfiguration<Transfer>
{
    public const string IdempotencyKeyIndexName = "ux_transfers_idempotency_key";

    private static readonly ValueConverter<EthereumAddress, string> _addressConverter =
        new(address => address.Value, value => new EthereumAddress(value));

    [SuppressMessage("Globalization", "CA1308", Justification = "Hashes are ASCII hex; Ethereum writes them in lowercase.")]
    public void Configure(EntityTypeBuilder<Transfer> builder)
    {
        builder.ToTable("transfers");
        builder.HasKey(transfer => transfer.Id).HasName("pk_transfers");

        builder.Property(transfer => transfer.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(transfer => transfer.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(128);
        builder.Property(transfer => transfer.TokenSymbol).HasColumnName("token_symbol").HasMaxLength(16);
        builder.Property(transfer => transfer.From).HasColumnName("from_address").HasMaxLength(42).HasConversion(_addressConverter);
        builder.Property(transfer => transfer.To).HasColumnName("to_address").HasMaxLength(42).HasConversion(_addressConverter);
        builder.Property(transfer => transfer.Amount).HasColumnName("amount").HasPrecision(38, 18);
        builder.Property(transfer => transfer.CreatedAt).HasColumnName("created_at");

        // Stored lowercase so a lookup in any case can use the unique index; EF converts query parameters the same way.
        builder.Property(transfer => transfer.TxHash)
            .HasColumnName("tx_hash")
            .HasMaxLength(66)
            .HasConversion(txHash => txHash!.ToLowerInvariant(), txHash => txHash);

        builder.HasIndex(transfer => transfer.IdempotencyKey).IsUnique().HasDatabaseName(IdempotencyKeyIndexName);
        builder.HasIndex(transfer => transfer.TxHash).IsUnique().HasDatabaseName("ux_transfers_tx_hash");

        builder.Ignore(transfer => transfer.IsSubmitted);
        builder.Ignore(transfer => transfer.DomainEvents);
    }
}
