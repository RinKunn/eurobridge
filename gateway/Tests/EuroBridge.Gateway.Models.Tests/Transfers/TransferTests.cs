using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Models.Transfers;
using EuroBridge.Gateway.TestDataGenerator.Transfers;

namespace EuroBridge.Gateway.Models.Tests.Transfers;

public class TransferTests
{
    [Fact]
    public void MarkSubmitted_RaisesTransferSubmittedEvent_WhenNotYetSubmitted()
    {
        // Arrange
        var transfer = new TransferBuilder().WithAmount(10m).Build();
        var submittedAt = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

        // Act
        transfer.MarkSubmitted("0xabc", submittedAt);

        // Assert
        transfer.DomainEvents.Should().ContainSingle().Which.Should().BeEquivalentTo(new TransferSubmittedDomainEvent(
            transfer.Id,
            transfer.IdempotencyKey,
            transfer.TokenSymbol,
            transfer.From,
            transfer.To,
            10m,
            "0xabc",
            submittedAt));
    }

    [Fact]
    public void MarkSubmitted_ThrowsWithoutRaisingSecondEvent_WhenAlreadySubmitted()
    {
        // Arrange
        var transfer = new TransferBuilder().Submitted("0xfirst").Build();

        // Act
        var act = () => transfer.MarkSubmitted("0xsecond", DateTimeOffset.UnixEpoch);

        // Assert
        act.Should().Throw<InvalidOperationException>();
        transfer.TxHash.Should().Be("0xfirst");
        transfer.DomainEvents.Should().ContainSingle();
    }

    [Fact]
    public void HasSamePayload_ReturnsTrue_WhenSymbolAndAddressDifferOnlyInCase()
    {
        // Arrange
        var transfer = new TransferBuilder()
            .WithTokenSymbol("EURC")
            .WithTo("0xabcdefabcdefabcdefabcdefabcdefabcdefabcd")
            .WithAmount(10m)
            .Build();

        // Act
        var result = transfer.HasSamePayload("eurc", new EthereumAddress("0xABCDEFABCDEFABCDEFABCDEFABCDEFABCDEFABCD"), 10.00m);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void HasSamePayload_ReturnsFalse_WhenAmountDiffers()
    {
        // Arrange
        var transfer = new TransferBuilder().WithAmount(10m).Build();

        // Act
        var result = transfer.HasSamePayload(transfer.TokenSymbol, transfer.To, 10.000001m);

        // Assert
        result.Should().BeFalse();
    }
}
