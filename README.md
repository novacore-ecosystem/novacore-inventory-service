# novacore-inventory-service

Stock of NovaCore: warehouses, quantities per variant, receipts, issues, transfers, adjustments, cycle counts, a ledger of every change, and reservations for orders.

## Place in NovaCore
**Serves:** `nova-oms` (stock levels, warehouses, movements, reservations for orders).
**Does not own:** the product catalog (product service); it only learns variants from it.
**Used by:** `nova-oms`, order flows that reserve stock.

Variants are learned from the product service. A variant that does not count stock is acknowledged and never blocks a sale; a bundle has no stock of its own and is limited by its counted parts.

## Run locally

Needs the .NET 10 SDK, PostgreSQL, MongoDB and Kafka, and access to the `github-nova` package feed.

```bash
dotnet run --project src/NovaCore.Inventory.DbMigrator
dotnet run --project src/NovaCore.Inventory.API
dotnet test
```

REST and gRPC listen on separate ports (`ASPNETCORE_HTTP_PORT`, `ASPNETCORE_GRPC_PORT`; 5330 and 5331 in Development). Multi-tenancy is off by default: everything lives in the host database.

## Routes

| Route | Use |
|---|---|
| `/warehouses` | Places stock is kept |
| `/stock` | Quantities, ledger and reorder points |
| `/documents` | Receipts, issues, transfers, adjustments |
| `/counts` | Cycle counts |
| `/reservations` | Hold, release and consume stock |
| `/deadletters` | Events that kept failing |

gRPC `InventoryGrpcService` reads stock and deducts or restocks it; callers send `x-service-key`.

## Events

| Topic | Effect |
|---|---|
| `product-service.variant*`, `product-service.productdeletedintegrationevent` | Keeps the list of variants |
| `order-service.ordercreatedintegrationevent` | Sets stock aside |
| `order-service.ordercancelledintegrationevent` | Puts it back |

An order id is the reservation reference, so a gRPC deduction and the event of the same order count once.

## Migrations

```bash
dotnet ef migrations add <Name> \
  --project src/NovaCore.Inventory.Persistence \
  --startup-project src/NovaCore.Inventory.Persistence
```

## Deploy

See [deploy/k8s/README.md](deploy/k8s/README.md).

## Tasks
Open and done work is tracked in `Tasks/README.md`.
