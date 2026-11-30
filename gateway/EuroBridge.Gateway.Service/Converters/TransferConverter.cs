using EuroBridge.Gateway.Contract.Models.Result;
using EuroBridge.Gateway.Contract.Models.Transfers;
using EuroBridge.Gateway.Models.Chain;
using EuroBridge.Gateway.Models.Transfers;

namespace EuroBridge.Gateway.Service.Converters;

internal static class TransferConverter
{
    public static TransferResult ConvertToContractTransfer(Transfer transfer) =>
        new()
        {
            IdempotencyKey = transfer.IdempotencyKey,
            Symbol = transfer.TokenSymbol,
            From = transfer.From.Value,
            To = transfer.To.Value,
            Amount = transfer.Amount,
            TxHash = transfer.TxHash ?? throw new InvalidOperationException($"Transfer {transfer.Id} has not been submitted."),
            CreatedAt = transfer.CreatedAt,
        };

    // Mapped by value; TransferStateTests fails if the two enums drift apart.
    public static TransferState ConvertToContractState(TransactionState state) => (TransferState)(int)state;
}
