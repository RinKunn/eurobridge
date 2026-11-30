namespace EuroBridge.Gateway.Service.Exceptions;

public sealed class IdempotencyKeyConflictException(string idempotencyKey)
    : Exception($"Idempotency-Key '{idempotencyKey}' was already used with a different payload.")
{
    public string IdempotencyKey { get; } = idempotencyKey;
}
