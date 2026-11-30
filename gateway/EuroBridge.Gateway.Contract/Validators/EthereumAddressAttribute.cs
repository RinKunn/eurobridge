using System.ComponentModel.DataAnnotations;

namespace EuroBridge.Gateway.Contract.Validators;

/// <summary>Validates that a string is an Ethereum address (<c>0x</c> followed by 40 hex characters).</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class EthereumAddressAttribute : ValidationAttribute
{
    /// <summary>Creates the attribute with a default error message.</summary>
    public EthereumAddressAttribute()
        : base("The {0} field must be an Ethereum address: 0x followed by 40 hex characters.")
    {
    }

    /// <inheritdoc />
    public override bool IsValid(object? value) => value is null || EthereumAddressValidator.IsValidAddress(value as string);
}
