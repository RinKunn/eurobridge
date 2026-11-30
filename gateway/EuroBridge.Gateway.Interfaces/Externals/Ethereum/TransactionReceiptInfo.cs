using System.Numerics;

namespace EuroBridge.Gateway.Interfaces.Externals.Ethereum;

/// <summary>The parts of a transaction receipt the gateway needs.</summary>
/// <param name="BlockNumber">Block the transaction was included in.</param>
/// <param name="Succeeded">False when the contract call reverted. A reverted transaction still uses its nonce.</param>
public sealed record TransactionReceiptInfo(BigInteger BlockNumber, bool Succeeded);
