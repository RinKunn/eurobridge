using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Models.Transfers;

namespace EuroBridge.Gateway.TestDataGenerator.Transfers;

public sealed class TransferBuilder
{
    public const string HotWallet = "0x1111111111111111111111111111111111111111";
    public const string Recipient = "0x2222222222222222222222222222222222222222";

    private string _idempotencyKey = "key-1";
    private string _tokenSymbol = "EURC";
    private string _to = Recipient;
    private decimal _amount = 10m;
    private string? _txHash;

    public TransferBuilder WithIdempotencyKey(string idempotencyKey)
    {
        _idempotencyKey = idempotencyKey;
        return this;
    }

    public TransferBuilder WithTokenSymbol(string tokenSymbol)
    {
        _tokenSymbol = tokenSymbol;
        return this;
    }

    public TransferBuilder WithTo(string to)
    {
        _to = to;
        return this;
    }

    public TransferBuilder WithAmount(decimal amount)
    {
        _amount = amount;
        return this;
    }

    public TransferBuilder Submitted(string txHash = "0xabc")
    {
        _txHash = txHash;
        return this;
    }

    public Transfer Build()
    {
        var createdAt = new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);
        var transfer = new Transfer(
            Guid.NewGuid(),
            _idempotencyKey,
            _tokenSymbol,
            new EthereumAddress(HotWallet),
            new EthereumAddress(_to),
            _amount,
            createdAt);
        if (_txHash is not null)
        {
            transfer.MarkSubmitted(_txHash, createdAt.AddSeconds(1));
        }

        return transfer;
    }
}
