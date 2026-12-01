using EuroBridge.Gateway.Models.Outbox;
using EuroBridge.Gateway.Repository.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EuroBridge.Gateway.Repository.IntegrationTests.Repositories;

public class OutboxRepositoryTests(PostgresFixture fixture)
{
    private static readonly DateTimeOffset _start = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ClaimPendingAsync_SkipsMessagesClaimedByAnotherBatch_WhenTwoRelaysClaimAtOnce()
    {
        // Arrange
        var ids = await AddPendingMessagesAsync(3);
        await using var firstContext = fixture.CreateContext();
        await using var secondContext = fixture.CreateContext();
        await using var first = await new OutboxRepository(firstContext).ClaimPendingAsync(2, TestContext.Current.CancellationToken);

        // Act
        await using var second = await new OutboxRepository(secondContext).ClaimPendingAsync(10, TestContext.Current.CancellationToken);

        // Assert
        first.Messages.Select(message => message.Id).Should().Equal(ids[0], ids[1]);
        second.Messages.Select(message => message.Id).Should().Equal(ids[2]);
    }

    [Fact]
    public async Task ClaimPendingAsync_DoesNotReturnPublishedMessages_WhenEarlierBatchWasCommitted()
    {
        // Arrange
        var ids = await AddPendingMessagesAsync(2);
        await using (var context = fixture.CreateContext())
        {
            await using var batch = await new OutboxRepository(context).ClaimPendingAsync(1, TestContext.Current.CancellationToken);
            batch.Messages[0].MarkPublished(_start.AddMinutes(1));
            await batch.CommitAsync(TestContext.Current.CancellationToken);
        }

        await using var nextContext = fixture.CreateContext();

        // Act
        await using var next = await new OutboxRepository(nextContext).ClaimPendingAsync(10, TestContext.Current.CancellationToken);

        // Assert
        next.Messages.Select(message => message.Id).Should().Equal(ids[1]);
    }

    [Fact]
    public async Task ClaimPendingAsync_ReturnsMessagesAgain_WhenEarlierBatchWasDisposedWithoutCommit()
    {
        // Arrange
        var ids = await AddPendingMessagesAsync(1);
        await using (var context = fixture.CreateContext())
        {
            await using var batch = await new OutboxRepository(context).ClaimPendingAsync(10, TestContext.Current.CancellationToken);
            batch.Messages[0].MarkPublished(_start.AddMinutes(1));
        }

        await using var nextContext = fixture.CreateContext();

        // Act
        await using var next = await new OutboxRepository(nextContext).ClaimPendingAsync(10, TestContext.Current.CancellationToken);

        // Assert
        next.Messages.Select(message => message.Id).Should().Equal(ids[0]);
    }

    // Marks whatever earlier tests left pending as published, so each test sees only its own messages.
    private async Task<List<Guid>> AddPendingMessagesAsync(int count)
    {
        await using var context = fixture.CreateContext();
        await context.OutboxMessages
            .Where(message => message.PublishedAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(message => message.PublishedAt, _start), TestContext.Current.CancellationToken);

        var messages = Enumerable.Range(0, count).Select(CreateMessage).ToList();
        context.OutboxMessages.AddRange(messages);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        return [.. messages.Select(message => message.Id)];
    }

    private static OutboxMessage CreateMessage(int index) =>
        new(Guid.CreateVersion7(), "test.message.v1", $$"""{"index": {{index}}}""", _start.AddSeconds(index));
}
