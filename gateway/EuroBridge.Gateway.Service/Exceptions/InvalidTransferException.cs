namespace EuroBridge.Gateway.Service.Exceptions;

public sealed class InvalidTransferException(IReadOnlyDictionary<string, string[]> errors)
    : Exception("The transfer request is invalid.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
