using System.ComponentModel.DataAnnotations;
using EuroBridge.Gateway.Contract.Validators;

namespace EuroBridge.Gateway.Contract.Models.Request;

/// <summary>Request to send ERC-20 tokens from the gateway's hot wallet.</summary>
public sealed class TransferRequest
{
    /// <summary>Symbol of a supported token, for example <c>EURC</c>. Case-insensitive.</summary>
    [Required]
    [StringLength(16, MinimumLength = 1)]
    public required string Symbol { get; init; }

    /// <summary>Recipient address: <c>0x</c> followed by 40 hex characters.</summary>
    [Required]
    [EthereumAddress]
    public required string To { get; init; }

    /// <summary>Amount in whole tokens, for example <c>12.50</c>. At most as many decimals as the token has.</summary>
    [Range(
        typeof(decimal),
        "0",
        "79228162514264337593543950335",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public required decimal Amount { get; init; }
}
