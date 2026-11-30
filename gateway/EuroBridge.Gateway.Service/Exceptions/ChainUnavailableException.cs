namespace EuroBridge.Gateway.Service.Exceptions;

public sealed class ChainUnavailableException(Exception innerException)
    : Exception("The Ethereum node call failed.", innerException);
