using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using EuroBridge.Gateway.Models.Common;

namespace EuroBridge.Gateway.Models.Chain;

public sealed partial class EthereumAddress : ValueObject
{
    public EthereumAddress(string value)
    {
        if (!IsValid(value))
        {
            throw new ArgumentException($"'{value}' is not a valid Ethereum address.", nameof(value));
        }

        Value = value;
    }

    public string Value { get; }

    public static bool IsValid([NotNullWhen(true)] string? value) => value is not null && AddressPattern().IsMatch(value);

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        // Mixed case in an address is only the EIP-55 checksum; both spellings are the same account.
        yield return Value.ToUpperInvariant();
    }

    [GeneratedRegex("^0x[0-9a-fA-F]{40}$")]
    private static partial Regex AddressPattern();
}
