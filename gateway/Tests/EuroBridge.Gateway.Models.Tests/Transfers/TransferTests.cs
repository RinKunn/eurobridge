using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.TestDataGenerator.Transfers;

namespace EuroBridge.Gateway.Models.Tests.Transfers;

public class TransferTests
{
    [Fact]
    public void MarkSubmitted_Throws_WhenAlreadySubmitted()
    {
        // Arrange
        var transfer = new TransferBuilder().Submitted("0xfirst").Build();

        // Act
        var act = () => transfer.MarkSubmitted("0xsecond");

        // Assert
        act.Should().Throw<InvalidOperationException>();
        transfer.TxHash.Should().Be("0xfirst");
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
