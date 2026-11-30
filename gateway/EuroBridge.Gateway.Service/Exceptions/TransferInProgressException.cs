namespace EuroBridge.Gateway.Service.Exceptions;

public sealed class TransferInProgressException(string idempotencyKey)
    : Exception($"A transfer with Idempotency-Key '{idempotencyKey}' is still being broadcast. Retry shortly.")
{
    public string IdempotencyKey { get; } = idempotencyKey;
}
