using NovaCore.Inventory.Application.Features.Warehouses.Common;

namespace NovaCore.Inventory.Application.Features.Warehouses.Queries.GetWarehouses;

public sealed record GetWarehousesQuery : IQuery<IReadOnlyList<WarehouseDto>>;
