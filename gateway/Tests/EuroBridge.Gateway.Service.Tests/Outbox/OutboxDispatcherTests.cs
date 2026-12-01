using EuroBridge.Gateway.Interfaces.Outbox;
using EuroBridge.Gateway.Models.Outbox;
using EuroBridge.Gateway.Service.Outbox;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace EuroBridge.Gateway.Service.Tests.Outbox;

public class OutboxDispatcherTests
{
    private readonly Mock<IOutboxRepository> _outboxRepository = new();
    private readonly Mock<IOutboxBatch> _batch = new();
    private readonly Mock<IOutboxPublisher> _outboxPublisher = new();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));
    private readonly List<Guid> _publishedIds = [];
    private readonly List<OutboxMessage> _messages =
    [
        CreateMessage(0),
        CreateMessage(1),
        CreateMessage(2),
    ];

    public OutboxDispatcherTests()
    {
        _batch.Setup(batch => batch.Messages).Returns(_messages);
        _outboxRepository.Setup(repository => repository.ClaimPendingAsync(50, It.IsAny<CancellationToken>())).ReturnsAsync(_batch.Object);
        _outboxPublisher
            .Setup(publisher => publisher.PublishAsync(It.IsAny<OutboxMessage>(), It.IsAny<CancellationToken>()))
            .Callback((OutboxMessage message, CancellationToken _) => _publishedIds.Add(message.Id))
            .Returns(Task.CompletedTask);
    }

    [Fact]
    public async Task DispatchBatchAsync_PublishesInOrderAndCommits_WhenEveryPublishSucceeds()
    {
        // Act
        var result = await CreateSut().DispatchBatchAsync(CancellationToken.None);

        // Assert
        result.Should().Be(3);
        _publishedIds.Should().Equal(_messages.Select(message => message.Id));
        _messages.Should().OnlyContain(message => message.PublishedAt == _timeProvider.GetUtcNow());
        _batch.Verify(batch => batch.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DispatchBatchAsync_StopsAtFailureAndCommitsEarlierMessages_WhenPublishFails()
    {
        // Arrange
        _outboxPublisher
            .Setup(publisher => publisher.PublishAsync(_messages[1], It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpRequestException());

        // Act
        var result = await CreateSut().DispatchBatchAsync(CancellationToken.None);

        // Assert
        result.Should().Be(1);
        _publishedIds.Should().Equal(_messages[0].Id);
        _messages[0].PublishedAt.Should().NotBeNull();
        _messages[1].PublishedAt.Should().BeNull();
        _messages[2].PublishedAt.Should().BeNull();
        _batch.Verify(batch => batch.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private static OutboxMessage CreateMessage(int index) =>
        new(Guid.NewGuid(), "test.message.v1", "{}", new DateTimeOffset(2026, 12, 1, 8, 0, index, TimeSpan.Zero));

    private OutboxDispatcher CreateSut() =>
        new(
            _outboxRepository.Object,
            _outboxPublisher.Object,
            _timeProvider,
            Options.Create(new OutboxOptions { PollInterval = TimeSpan.FromSeconds(1), BatchSize = 50 }),
            NullLogger<OutboxDispatcher>.Instance);
}
