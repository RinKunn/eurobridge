using System.Numerics;
using EuroBridge.Gateway.Contract.Models.Transfers;
using EuroBridge.Gateway.Interfaces.Externals.Ethereum;
using EuroBridge.Gateway.Interfaces.Tokens;
using EuroBridge.Gateway.Interfaces.Transfers;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Models.Transfers;
using EuroBridge.Gateway.Service.Exceptions;
using EuroBridge.Gateway.Service.Transfers;
using EuroBridge.Gateway.TestDataGenerator.Transfers;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace EuroBridge.Gateway.Service.Tests.Transfers;

public class TransferServiceTests
{
    private const string _txHash = "0x5555555555555555555555555555555555555555555555555555555555555555";

    private static readonly TokenInfo _eurc = new("EURC", new EthereumAddress("0x08210F9170F89Ab7658F0B5E3fF39b0E03C594D4"), 6);

    private readonly Mock<ITokenService> _tokenService = new();
    private readonly Mock<ITransferRepository> _transferRepository = new();
    private readonly Mock<IEthereumProxy> _ethereumProxy = new();
    private readonly FakeTimeProvider _timeProvider = new(new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.Zero));

    public TransferServiceTests()
    {
        _tokenService.Setup(service => service.GetToken("EURC")).Returns(_eurc);
        _ethereumProxy.Setup(proxy => proxy.HotWalletAddress).Returns(new EthereumAddress(TransferBuilder.HotWallet));
        _ethereumProxy
            .Setup(proxy => proxy.SendTransferAsync(_eurc, It.IsAny<EthereumAddress>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(_txHash);
    }

    [Fact]
    public async Task SubmitAsync_ReturnsCreatedAndBroadcastsOnce_WhenKeyIsNew()
    {
        // Arrange
        StoreIncomingTransfer();
        var request = new TransferRequestBuilder().Build();

        // Act
        var result = await CreateSut().SubmitAsync("key-1", request, CancellationToken.None);

        // Assert
        result.Outcome.Should().Be(SubmitOutcome.Created);
        result.Transfer.TxHash.Should().Be(_txHash);
        result.Transfer.CreatedAt.Should().Be(_timeProvider.GetUtcNow());
        _ethereumProxy.Verify(
            proxy => proxy.SendTransferAsync(_eurc, It.IsAny<EthereumAddress>(), request.Amount, It.IsAny<CancellationToken>()),
            Times.Once);
        _transferRepository.Verify(
            repository => repository.UpdateAsync(It.Is<Transfer>(transfer => transfer.TxHash == _txHash), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task SubmitAsync_ReturnsReplayedWithoutBroadcasting_WhenSameKeyAndPayloadWasSubmitted()
    {
        // Arrange
        var existing = new TransferBuilder().WithAmount(10m).Submitted(_txHash).Build();
        StoreExistingTransfer(existing);

        // Act
        var result = await CreateSut().SubmitAsync("key-1", new TransferRequestBuilder().WithAmount(10m).Build(), CancellationToken.None);

        // Assert
        result.Outcome.Should().Be(SubmitOutcome.Replayed);
        result.Transfer.TxHash.Should().Be(_txHash);
        VerifyNothingBroadcast();
    }

    [Fact]
    public async Task SubmitAsync_ThrowsIdempotencyKeyConflict_WhenSameKeyHasDifferentPayload()
    {
        // Arrange
        StoreExistingTransfer(new TransferBuilder().WithAmount(10m).Submitted(_txHash).Build());

        // Act
        var act = () => CreateSut().SubmitAsync("key-1", new TransferRequestBuilder().WithAmount(11m).Build(), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<IdempotencyKeyConflictException>();
        VerifyNothingBroadcast();
    }

    [Fact]
    public async Task SubmitAsync_ThrowsTransferInProgress_WhenSameKeyIsStillBroadcasting()
    {
        // Arrange
        StoreExistingTransfer(new TransferBuilder().WithAmount(10m).Build());

        // Act
        var act = () => CreateSut().SubmitAsync("key-1", new TransferRequestBuilder().WithAmount(10m).Build(), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<TransferInProgressException>();
        VerifyNothingBroadcast();
    }

    [Fact]
    public async Task SubmitAsync_FreesTheKey_WhenBroadcastFails()
    {
        // Arrange
        StoreIncomingTransfer();
        _ethereumProxy
            .Setup(proxy => proxy.SendTransferAsync(_eurc, It.IsAny<EthereumAddress>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ChainUnavailableException(new HttpRequestException()));

        // Act
        var act = () => CreateSut().SubmitAsync("key-1", new TransferRequestBuilder().Build(), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ChainUnavailableException>();
        _transferRepository.Verify(
            repository => repository.RemoveAsync(It.Is<Transfer>(transfer => transfer.IdempotencyKey == "key-1"), CancellationToken.None),
            Times.Once);
        _transferRepository.Verify(
            repository => repository.UpdateAsync(It.IsAny<Transfer>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SubmitAsync_ThrowsInvalidTransferWithoutReservingKey_WhenAmountHasMoreDecimalsThanToken()
    {
        // Arrange
        var request = new TransferRequestBuilder().WithAmount(1.0000001m).Build();

        // Act
        var act = () => CreateSut().SubmitAsync("key-1", request, CancellationToken.None);

        // Assert
        (await act.Should().ThrowAsync<InvalidTransferException>())
            .Which.Errors.Should().ContainKey("Amount");
        _transferRepository.Verify(
            repository => repository.GetOrAddAsync(It.IsAny<Transfer>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData(false, true, 0, 0, TransferState.Pending)]
    [InlineData(true, false, 100, 200, TransferState.Failed)]
    [InlineData(true, true, 101, 100, TransferState.Included)]
    [InlineData(true, true, 100, 100, TransferState.Finalized)]
    public async Task GetStatusAsync_ReturnsChainState_WhenReceiptAndFinalizedBlockAreKnown(
        bool hasReceipt,
        bool succeeded,
        long blockNumber,
        long finalizedBlock,
        TransferState expected)
    {
        // Arrange
        var receipt = hasReceipt ? new TransactionReceiptInfo(new BigInteger(blockNumber), succeeded) : null;
        _ethereumProxy.Setup(proxy => proxy.GetReceiptAsync(_txHash, It.IsAny<CancellationToken>())).ReturnsAsync(receipt);
        _ethereumProxy
            .Setup(proxy => proxy.GetFinalizedBlockNumberAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BigInteger(finalizedBlock));

        // Act
        var result = await CreateSut().GetStatusAsync(_txHash, CancellationToken.None);

        // Assert
        result.State.Should().Be(expected);
    }

    private TransferService CreateSut() =>
        new(_tokenService.Object, _transferRepository.Object, _ethereumProxy.Object, _timeProvider, NullLogger<TransferService>.Instance);

    private void StoreIncomingTransfer() =>
        _transferRepository
            .Setup(repository => repository.GetOrAddAsync(It.IsAny<Transfer>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transfer transfer, CancellationToken _) => transfer);

    private void StoreExistingTransfer(Transfer existing) =>
        _transferRepository
            .Setup(repository => repository.GetOrAddAsync(It.IsAny<Transfer>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

    private void VerifyNothingBroadcast() =>
        _ethereumProxy.Verify(
            proxy => proxy.SendTransferAsync(It.IsAny<TokenInfo>(), It.IsAny<EthereumAddress>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()),
            Times.Never);
}
