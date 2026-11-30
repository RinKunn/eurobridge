using System.ComponentModel.DataAnnotations;

namespace EuroBridge.Gateway.Service.Externals.Ethereum;

public sealed class ChainOptions
{
    public const string SectionName = "Chain";

    private const long _sepoliaChainId = 11155111;

    [Required]
    public required Uri RpcUrl { get; init; }

    // Dev-only hot wallet key from user-secrets or env vars. The signer service (roadmap) replaces it with HSM / KMS signing.
    [Required]
    public required string HotWalletKey { get; init; }

    [Range(1, long.MaxValue)]
    public long ChainId { get; init; } = _sepoliaChainId;

    public IReadOnlyList<TokenOptions> Tokens { get; init; } = [];
}
