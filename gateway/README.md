# EuroBridge Gateway

.NET 10 Web API that moves ERC-20 tokens (USDC, EURC, eEUR) on Ethereum **Sepolia testnet**: token list, hot wallet,
balances, idempotent transfers and finality status. Testnet only; never configure a key that holds real funds.

## What works today

- `GET /health`: liveness (no database yet)
- `GET /openapi/v1.json`: OpenAPI document
- `GET /api/v1/tokens`: supported tokens from configuration (tokens with an empty contract address are skipped)
- `GET /api/v1/hot-wallet`: address the gateway sends from
- `GET /api/v1/balances/{symbol}/{address}`: ERC-20 balance at the latest block
- `POST /api/v1/transfers`: broadcasts a transfer. Requires an `Idempotency-Key` header:
  - new key → `202 Accepted` with a `Location` header pointing to the status endpoint
  - same key and payload → `200 OK` with the first transfer, nothing broadcast again
  - same key, different payload → `409 Conflict`
  - same key while the first request is still broadcasting → `409 Conflict` (retry shortly)
- `GET /api/v1/transfers/{txHash}`: `Pending` (not in a block) → `Included` (in a block that can still be
  reorganised away) → `Finalized` (can no longer be reverted, about 13 minutes on Sepolia), or `Failed` (the
  token contract reverted it). Only `Finalized` transfers may be booked.

### Errors

All errors are RFC 7807 Problem Details (`application/problem+json`), mapped in
`EuroBridge.Gateway.Api/ExceptionHandling/GatewayExceptionHandler.cs`:

| Status | When |
|---|---|
| 400 | Invalid input (all field errors listed at once), unknown token, more decimals than the token has |
| 409 | Idempotency-Key reused with a different payload, or still in progress |
| 424 | The Ethereum node call failed |
| 500 | Anything unexpected |

### Authorization

No authentication yet: every endpoint is declared `[AllowAnonymous]`. OAuth 2.0 client credentials with the roles
`Transfers.Reader` / `Transfers.Writer` are on the roadmap.

## Known limitations (v0.1)

- Transfers are stored in memory: lost on restart, not shared between instances.
- Nonces are counted in memory, so only one gateway instance may send.
- If the node accepts a transaction but the response is lost, the key is freed and a client retry sends a second
  transaction. The planned transaction tracker fixes this by storing the signed transaction before broadcasting.
- The hot wallet key comes from configuration (user-secrets / env var), not from an HSM or KMS.

## Run locally

Prerequisites: .NET SDK 10, a Sepolia RPC URL (for example from Infura or Alchemy), and a **testnet-only** private key
funded with Sepolia ETH for gas.

```powershell
dotnet user-secrets set "Chain:RpcUrl" "https://sepolia.infura.io/v3/<project-id>" --project EuroBridge.Gateway.Api
dotnet user-secrets set "Chain:HotWalletKey" "<testnet-only private key>" --project EuroBridge.Gateway.Api
dotnet run --project EuroBridge.Gateway.Api
```

The API listens on `http://localhost:5080`. `requests.http` has a request for every endpoint. In containers, use the
environment variables `Chain__RpcUrl` and `Chain__HotWalletKey`. Missing settings fail at startup.

Tokens are configured under `Chain:Tokens` in `EuroBridge.Gateway.Api/appsettings.json`. Adding an ERC-20 token is
configuration only.

## Build and test

```powershell
dotnet build EuroBridge.Gateway.slnx -c Release   # warnings are errors
dotnet test Tests/EuroBridge.Gateway.Service.Tests/EuroBridge.Gateway.Service.Tests.csproj
docker build -t eurobridge-gateway .
```

## Solution layout

| Project | Holds |
|---|---|
| `EuroBridge.Gateway.Models` | Domain: `Transfer` entity, `EthereumAddress` value object, `TransactionState` |
| `EuroBridge.Gateway.Contract` | Public request/result DTOs and validators (packable for clients) |
| `EuroBridge.Gateway.Interfaces` | Service, repository and `IEthereumProxy` interfaces, internal DTOs |
| `EuroBridge.Gateway.Service` | Business logic, `EthereumProxy` (Nethereum), exceptions, converters |
| `EuroBridge.Gateway.Repository` | In-memory transfer store (PostgreSQL next) |
| `EuroBridge.Gateway.Api` | Host: `Program.cs`, controllers, exception mapping |
| `Tests/` | One test project per layer with logic, plus `TestDataGenerator` |

Design rules: `../DOTNET_DESIGN_RULES.md`.

### Dependency notes

- Nethereum.Web3 is pinned at 4.29.0. It pulls in Newtonsoft.Json 11.0.2, which has a known vulnerability, so
  `EuroBridge.Gateway.Service` references Newtonsoft.Json 13.0.4 directly.
- Nethereum 4.29.0 declares `Microsoft.Extensions.Logging.Abstractions < 10.0.0`. The test host needs 10.x, so
  `EuroBridge.Gateway.Api.Tests` suppresses NU1608. Nethereum 6+ removes that cap.

## Roadmap

1. PostgreSQL transfer store + transactional outbox; `/health` checks the database
2. Transaction tracker: DB-allocated nonces, stuck-transaction speed-up, reorg detection, rebroadcast
3. Deposit detection for incoming USDC/EURC (finalized blocks only)
4. OAuth 2.0 client credentials, signed webhooks
5. OpenTelemetry tracing; Terraform for GKE and Cloud SQL
