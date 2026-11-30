namespace EuroBridge.Gateway.Contract.Models.Result;

/// <summary>The wallet the gateway sends transfers from.</summary>
public sealed class HotWalletResult
{
    /// <summary>Address of the hot wallet.</summary>
    public required string Address { get; init; }
}
