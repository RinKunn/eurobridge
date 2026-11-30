using EuroBridge.Gateway.Models.Chain;

namespace EuroBridge.Gateway.Models.Tests.Chain;

public class EthereumAddressTests
{
    [Theory]
    [InlineData("")]
    [InlineData("0x")]
    [InlineData("1111111111111111111111111111111111111111")]
    [InlineData("0x111111111111111111111111111111111111111")]
    [InlineData("0x11111111111111111111111111111111111111111")]
    [InlineData("0x111111111111111111111111111111111111111g")]
    public void Constructor_Throws_WhenValueIsNotAnAddress(string value)
    {
        // Act
        var act = () => new EthereumAddress(value);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Equals_ReturnsTrue_WhenAddressesDifferOnlyInCase()
    {
        // Arrange
        var checksummed = new EthereumAddress("0x08210F9170F89Ab7658F0B5E3fF39b0E03C594D4");
        var lowercase = new EthereumAddress("0x08210f9170f89ab7658f0b5e3ff39b0e03c594d4");

        // Act
        var result = checksummed == lowercase;

        // Assert
        result.Should().BeTrue();
        checksummed.GetHashCode().Should().Be(lowercase.GetHashCode());
    }
}
