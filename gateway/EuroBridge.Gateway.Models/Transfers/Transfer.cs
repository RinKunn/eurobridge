using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Models.Common;

namespace EuroBridge.Gateway.Models.Transfers;

public class Transfer : AggregateRoot
{
    public Transfer(
        Guid id,
        string idempotencyKey,
        string tokenSymbol,
        EthereumAddress from,
        EthereumAddress to,
        decimal amount,
        DateTimeOffset createdAt)
        : base(id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenSymbol);
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        IdempotencyKey = idempotencyKey;
        TokenSymbol = tokenSymbol;
        From = from;
        To = to;
        Amount = amount;
        CreatedAt = createdAt;
    }

    protected Transfer()
    {
    }

    public string IdempotencyKey { get; private set; } = null!;

    public string TokenSymbol { get; private set; } = null!;

    public EthereumAddress From { get; private set; } = null!;

    public EthereumAddress To { get; private set; } = null!;

    public decimal Amount { get; private set; }

    public string? TxHash { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public bool IsSubmitted => TxHash is not null;

    public void MarkSubmitted(string txHash, DateTimeOffset submittedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(txHash);
        if (IsSubmitted)
        {
            throw new InvalidOperationException($"Transfer {Id} was already submitted as {TxHash}.");
        }

        TxHash = txHash;
        AddDomainEvent(new TransferSubmittedDomainEvent(Id, IdempotencyKey, TokenSymbol, From, To, Amount, txHash, submittedAt));
    }

    public bool HasSamePayload(string tokenSymbol, EthereumAddress to, decimal amount) =>
        string.Equals(TokenSymbol, tokenSymbol, StringComparison.OrdinalIgnoreCase)
        && To == to
        && Amount == amount;
}
