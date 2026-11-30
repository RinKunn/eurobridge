namespace EuroBridge.Gateway.Service.Exceptions;

public sealed class UnknownTokenException(string symbol)
    : Exception($"Token '{symbol}' is not supported.")
{
    public string Symbol { get; } = symbol;
}
