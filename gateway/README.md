# EuroBridge Gateway

.NET 10 Web API that moves ERC-20 tokens (USDC, EURC, eEUR) on Ethereum **Sepolia testnet**: token list, hot wallet,
balances, idempotent transfers and finality status. Testnet only; never configure a key that holds real funds.

## What works today

- `GET /health`: `200 Healthy` when the gateway can reach its database, otherwise `503 Unhealthy`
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

### Persistence and outbox

Transfers are stored in PostgreSQL (schema `gateway`, table `transfers`). A unique index on the Idempotency-Key
decides which of two concurrent requests with the same key wins; the other gets the stored transfer back.

Saving a transfer's txHash also writes a `transfer.submitted.v1` message to `outbox_messages`, in the same transaction.
`Transfer.MarkSubmitted` raises a domain event, and `GatewayDbContext` turns domain events into outbox rows while it
saves, so a committed txHash always has its event and a rolled-back one never does.

A background relay (`OutboxDispatchWorker`) delivers the messages:

- It claims a batch of unpublished rows with `SELECT … FOR UPDATE SKIP LOCKED`, so several gateway instances can
  relay side by side without delivering the same row twice at once.
- It publishes oldest first and stops at the first failure, so a message is never delivered before an older one. The
  failed message is retried on the next poll (`Outbox:PollInterval`, default 2 s).
- Delivery is at least once: if the commit fails after publishing, the messages are published again. Consumers
  deduplicate on the message id.
- Nothing consumes the events yet, so the only publisher writes each message to the log. Signed webhooks will add a
  real one behind `IOutboxPublisher`.

The payload is `EuroBridge.Gateway.Contract.Models.Events.TransferSubmittedEvent` as camelCase JSON.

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

## Known limitations

- Nonces are counted in memory, so only one gateway instance may send.
- If the node accepts a transaction but the response is lost, the key is freed and a client retry sends a second
  transaction. The planned transaction tracker fixes this by storing the signed transaction before broadcasting.
- If the transaction is broadcast but saving its txHash fails (database down), the transfer stays without a hash and
  its key keeps answering `409 Conflict`. Nothing is sent twice, but the transfer needs manual follow-up until the
  transaction tracker exists.
- Outbox messages only go to the log (see above).
- The hot wallet key comes from configuration (user-secrets / env var), not from an HSM or KMS.

## Run locally

Prerequisites: .NET SDK 10, Docker, a Sepolia RPC URL (for example from Infura or Alchemy), and a **testnet-only**
private key funded with Sepolia ETH for gas.

```powershell
docker compose -f ../compose.yaml up -d                                      # local PostgreSQL 17
dotnet tool restore                                                          # dotnet-ef, pinned in .config
dotnet ef database update --project EuroBridge.Gateway.Repository            # apply migrations
dotnet user-secrets set "Chain:RpcUrl" "https://sepolia.infura.io/v3/<project-id>" --project EuroBridge.Gateway.Api
dotnet user-secrets set "Chain:HotWalletKey" "<testnet-only private key>" --project EuroBridge.Gateway.Api
dotnet run --project EuroBridge.Gateway.Api
```

The API listens on `http://localhost:5080`. `requests.http` has a request for every endpoint. In containers, use the
environment variables `Chain__RpcUrl`, `Chain__HotWalletKey` and `Database__ConnectionString`. Missing settings fail
at startup.

`appsettings.Development.json` points `Database:ConnectionString` at the compose database. Its credentials only exist
on your machine; any other environment supplies its own connection string as a secret.

Migrations are never applied at application startup; apply them as a separate step (`dotnet ef database update`
above). To change the schema:

```powershell
dotnet ef migrations add <Name> --project EuroBridge.Gateway.Repository
```

`dotnet ef` uses `GatewayDbContextFactory`, which connects to the compose database unless
`Database__ConnectionString` is set.

Tokens are configured under `Chain:Tokens` in `EuroBridge.Gateway.Api/appsettings.json`. Adding an ERC-20 token is
configuration only.

## Build and test

```powershell
dotnet build EuroBridge.Gateway.slnx -c Release   # warnings are errors
dotnet test Tests/EuroBridge.Gateway.Models.Tests/EuroBridge.Gateway.Models.Tests.csproj
dotnet test Tests/EuroBridge.Gateway.Contract.Tests/EuroBridge.Gateway.Contract.Tests.csproj
dotnet test Tests/EuroBridge.Gateway.Service.Tests/EuroBridge.Gateway.Service.Tests.csproj
dotnet test Tests/EuroBridge.Gateway.Api.Tests/EuroBridge.Gateway.Api.Tests.csproj
docker build -t eurobridge-gateway .
```

The API tests replace PostgreSQL with in-memory SQLite and don't start the outbox relay.

`Tests/EuroBridge.Gateway.Repository.IntegrationTests` runs against a real PostgreSQL that Testcontainers starts in
Docker. It covers the idempotency race, the outbox row written together with the txHash, and the relay's
`SKIP LOCKED` claims. It needs Docker running, so keep it out of a plain unit-test run:

```powershell
dotnet test Tests/EuroBridge.Gateway.Repository.IntegrationTests/EuroBridge.Gateway.Repository.IntegrationTests.csproj
```

## Solution layout

| Project | Holds |
|---|---|
| `EuroBridge.Gateway.Models` | Domain: `Transfer` aggregate and its domain events, `OutboxMessage`, `EthereumAddress` value object, `TransactionState` |
| `EuroBridge.Gateway.Contract` | Public request/result DTOs, event payloads and validators (packable for clients) |
| `EuroBridge.Gateway.Interfaces` | Service, repository, outbox and `IEthereumProxy` interfaces, internal DTOs |
| `EuroBridge.Gateway.Service` | Business logic, `EthereumProxy` (Nethereum), outbox relay, exceptions, converters |
| `EuroBridge.Gateway.Repository` | EF Core + Npgsql: `GatewayDbContext`, entity configurations, migrations, transfer and outbox repositories |
| `EuroBridge.Gateway.Api` | Host: `Program.cs`, controllers, exception mapping |
| `Tests/` | One test project per layer with logic, the PostgreSQL integration tests, plus `TestDataGenerator` |

Design rules: `../DOTNET_DESIGN_RULES.md`.

### Dependency notes

- Nethereum.Web3 is pinned at 4.29.0. It pulls in Newtonsoft.Json 11.0.2, which has a known vulnerability, so
  `EuroBridge.Gateway.Service` references Newtonsoft.Json 13.0.4 directly.
- Nethereum 4.29.0 declares `Microsoft.Extensions.Logging.Abstractions < 10.0.0`. The test host needs 10.x, so
  `EuroBridge.Gateway.Api.Tests` suppresses NU1608. Nethereum 6+ removes that cap.

## Roadmap

1. Transaction tracker: DB-allocated nonces, stuck-transaction speed-up, reorg detection, rebroadcast
2. Deposit detection for incoming USDC/EURC (finalized blocks only)
3. OAuth 2.0 client credentials, signed webhooks
4. OpenTelemetry tracing; Terraform for GKE and Cloud SQL
