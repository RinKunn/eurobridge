# EuroBridge

An orchestration layer that moves euro stablecoins between banking systems and Ethereum. It runs on the
Ethereum **Sepolia testnet** only: no real funds are involved, and no key holding real funds should ever be configured.

## What works today

**[Gateway](gateway/README.md)** (.NET 10, ASP.NET Core, Nethereum): a REST API that holds a hot wallet and moves
ERC-20 tokens (USDC, EURC) on Sepolia.

- Token list, hot-wallet address and ERC-20 balances
- Transfers with an `Idempotency-Key` header: a retried request never sends the tokens twice
- Transfer status that follows the transaction to finality: `Pending` → `Included` → `Finalized` (or `Failed`)
- Errors as RFC 7807 Problem Details
- Unit and API tests, Dockerfile

Transfers and nonces are kept in memory for now; see the gateway's
[known limitations](gateway/README.md#known-limitations-v01).

## Quick start

Needs the .NET 10 SDK, a Sepolia RPC URL (for example from Infura) and a testnet-only private key funded with
Sepolia ETH.

```powershell
cd gateway
dotnet user-secrets set "Chain:RpcUrl" "https://sepolia.infura.io/v3/<api-key>" --project EuroBridge.Gateway.Api
dotnet user-secrets set "Chain:HotWalletKey" "<testnet-only private key>" --project EuroBridge.Gateway.Api
dotnet run --project EuroBridge.Gateway.Api
```

Then use `gateway/requests.http`. Details are in the [gateway README](gateway/README.md).

## Repository layout

| Folder | Holds |
|---|---|
| `gateway/` | Gateway service: its own solution (`EuroBridge.Gateway.slnx`), tests and Dockerfile |

Each service gets its own folder, solution and database.

## Roadmap

1. PostgreSQL transfer store + transactional outbox
2. Transaction tracker: database-allocated nonces, stuck-transaction speed-up, reorg detection, rebroadcast
3. Deposit detection for incoming USDC/EURC (finalized blocks only)
4. eEUR: own ERC-20 euro token (Solidity, Foundry, OpenZeppelin) with minter allowances, pause and blocklist
5. Payment orchestrator: SEPA Instant / ISO 20022 pacs.008 in, pacs.002 out, saga
6. Signer service: PKCS#11 via SoftHSM, Google Cloud KMS, BIP32/SLIP-0010, mTLS
7. Compliance service (Python): sanctions/AML screening, Travel Rule data
8. OAuth 2.0 client credentials on the APIs, signed webhooks
9. CI, Terraform for GKE and Cloud SQL, OpenTelemetry tracing
