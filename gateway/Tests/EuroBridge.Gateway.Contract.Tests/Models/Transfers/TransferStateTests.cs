using EuroBridge.Gateway.Contract.Models.Transfers;
using EuroBridge.Gateway.Models.Chain;

namespace EuroBridge.Gateway.Contract.Tests.Models.Transfers;

public class TransferStateTests
{
    [Fact]
    public void TransferState_MatchesTransactionState_WhenComparedByNameAndValue()
    {
        // Arrange
        var domain = Enum.GetValues<TransactionState>().ToDictionary(state => state.ToString(), state => (int)state);

        // Act
        var contract = Enum.GetValues<TransferState>().ToDictionary(state => state.ToString(), state => (int)state);

        // Assert
        contract.Should().BeEquivalentTo(domain);
    }
}
