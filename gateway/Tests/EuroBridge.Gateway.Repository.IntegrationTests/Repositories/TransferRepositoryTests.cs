using System.Security.Cryptography;
using System.Text.Json;
using EuroBridge.Gateway.Contract.Models.Events;
using EuroBridge.Gateway.Repository.Converters;
using EuroBridge.Gateway.Repository.Repositories;
using EuroBridge.Gateway.TestDataGenerator.Transfers;
using Microsoft.EntityFrameworkCore;

namespace EuroBridge.Gateway.Repository.IntegrationTests.Repositories;

public class TransferRepositoryTests(PostgresFixture fixture)
{
    [Fact]
    public async Task GetOrAddAsync_StoresExactlyOneTransfer_WhenRequestsWithSameKeyRace()
    {
        // Arrange
        var key = $"race-{Guid.NewGuid()}";
        var contexts = Enumerable.Range(0, 8).Select(_ => fixture.CreateContext()).ToList();

        // Act
        var results = await Task.WhenAll(contexts.Select(context =>
            new TransferRepository(context).GetOrAddAsync(new TransferBuilder().WithIdempotencyKey(key).Build(), TestContext.Current.CancellationToken)));

        // Assert
        results.Select(transfer => transfer.Id).Distinct().Should().ContainSingle();
        await using var verify = fixture.CreateContext();
        (await verify.Transfers.CountAsync(transfer => transfer.IdempotencyKey == key, TestContext.Current.CancellationToken))
            .Should().Be(1);
        await Task.WhenAll(contexts.Select(context => context.DisposeAsync().AsTask()));
    }

    [Fact]
    public async Task UpdateAsync_StoresTxHashAndOutboxMessage_WhenTransferWasSubmitted()
    {
        // Arrange
        var key = $"submit-{Guid.NewGuid()}";
        var txHash = NewTxHash();
        var submittedAt = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
        await using (var context = fixture.CreateContext())
        {
            var repository = new TransferRepository(context);
            var transfer = await repository.GetOrAddAsync(
                new TransferBuilder().WithIdempotencyKey(key).WithAmount(12.5m).Build(),
                TestContext.Current.CancellationToken);
            transfer.MarkSubmitted(txHash, submittedAt);

            // Act
            await repository.UpdateAsync(transfer, TestContext.Current.CancellationToken);
        }

        // Assert
        await using var verify = fixture.CreateContext();
        var stored = await verify.Transfers.SingleAsync(transfer => transfer.IdempotencyKey == key, TestContext.Current.CancellationToken);
        stored.TxHash.Should().Be(txHash);

        var messages = await verify.OutboxMessages
            .Where(message => message.Type == OutboxMessageConverter.TransferSubmittedType)
            .ToListAsync(TestContext.Current.CancellationToken);
        var message = messages.Should().ContainSingle(candidate => candidate.Payload.Contains(txHash)).Subject;
        message.OccurredAt.Should().Be(submittedAt);
        message.PublishedAt.Should().BeNull();
        JsonSerializer.Deserialize<TransferSubmittedEvent>(message.Payload, JsonSerializerOptions.Web).Should().BeEquivalentTo(new
        {
            IdempotencyKey = key,
            Symbol = "EURC",
            From = TransferBuilder.HotWallet,
            To = TransferBuilder.Recipient,
            Amount = 12.5m,
            TxHash = txHash,
            SubmittedAt = submittedAt,
        });
    }

    [Fact]
    public async Task FindByTxHashAsync_FindsTransfer_WhenHashDiffersInCase()
    {
        // Arrange
        var bytes = RandomNumberGenerator.GetBytes(32);
        await using (var context = fixture.CreateContext())
        {
            var repository = new TransferRepository(context);
            var transfer = await repository.GetOrAddAsync(
                new TransferBuilder().WithIdempotencyKey($"case-{Guid.NewGuid()}").Build(),
                TestContext.Current.CancellationToken);
            transfer.MarkSubmitted("0x" + Convert.ToHexString(bytes), DateTimeOffset.UtcNow);
            await repository.UpdateAsync(transfer, TestContext.Current.CancellationToken);
        }

        await using var verify = fixture.CreateContext();

        // Act
        var found = await new TransferRepository(verify).FindByTxHashAsync("0x" + Convert.ToHexStringLower(bytes), TestContext.Current.CancellationToken);

        // Assert
        found.Should().NotBeNull();
        found!.TxHash.Should().Be("0x" + Convert.ToHexStringLower(bytes));
    }

    private static string NewTxHash() => "0x" + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
}
