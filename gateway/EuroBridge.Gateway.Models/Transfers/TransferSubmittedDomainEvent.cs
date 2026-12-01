using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Models.Common;

namespace EuroBridge.Gateway.Models.Transfers;

public sealed record TransferSubmittedDomainEvent(
    Guid TransferId,
    string IdempotencyKey,
    string TokenSymbol,
    EthereumAddress From,
    EthereumAddress To,
    decimal Amount,
    string TxHash,
    DateTimeOffset OccurredAt) : IDomainEvent;
