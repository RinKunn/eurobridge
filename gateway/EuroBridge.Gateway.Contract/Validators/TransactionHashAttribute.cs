using System.ComponentModel.DataAnnotations;

namespace EuroBridge.Gateway.Contract.Validators;

/// <summary>Validates that a string is a transaction hash (<c>0x</c> followed by 64 hex characters).</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class TransactionHashAttribute : ValidationAttribute
{
    /// <summary>Creates the attribute with a default error message.</summary>
    public TransactionHashAttribute()
        : base("The {0} field must be a transaction hash: 0x followed by 64 hex characters.")
    {
    }

    /// <inheritdoc />
    public override bool IsValid(object? value) => value is null || EthereumAddressValidator.IsValidTransactionHash(value as string);
}
