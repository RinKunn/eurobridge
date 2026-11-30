using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace EuroBridge.Gateway.Contract.Validators;

/// <summary>
/// Checks the hex format of Ethereum addresses and transaction hashes, without depending on a blockchain library.
/// </summary>
public static partial class EthereumAddressValidator
{
    /// <summary>Returns true when <paramref name="value"/> is <c>0x</c> followed by 40 hex characters.</summary>
    /// <param name="value">The address to check.</param>
    /// <returns>True for a well-formed address.</returns>
    public static bool IsValidAddress([NotNullWhen(true)] string? value) => value is not null && AddressPattern().IsMatch(value);

    /// <summary>Returns true when <paramref name="value"/> is <c>0x</c> followed by 64 hex characters.</summary>
    /// <param name="value">The transaction hash to check.</param>
    /// <returns>True for a well-formed transaction hash.</returns>
    public static bool IsValidTransactionHash([NotNullWhen(true)] string? value) => value is not null && TransactionHashPattern().IsMatch(value);

    [GeneratedRegex("^0x[0-9a-fA-F]{40}$")]
    private static partial Regex AddressPattern();

    [GeneratedRegex("^0x[0-9a-fA-F]{64}$")]
    private static partial Regex TransactionHashPattern();
}
