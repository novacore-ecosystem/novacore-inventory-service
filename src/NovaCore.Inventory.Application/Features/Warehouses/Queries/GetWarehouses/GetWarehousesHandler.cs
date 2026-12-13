using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Warehouses.Common;

namespace NovaCore.Inventory.Application.Features.Warehouses.Queries.GetWarehouses;

public sealed class GetWarehousesHandler(
    IWarehouseStore warehouseStore) : IQueryHandler<GetWarehousesQuery, IReadOnlyList<WarehouseDto>>
{
    public async Task<IReadOnlyList<WarehouseDto>> Handle(
        GetWarehousesQuery request,
        CancellationToken ct = default)
    {
        var warehouses = await warehouseStore.ListAsync(ct);
        var result = warehouses
            .Select(WarehouseDto.From)
            .ToList();

        return result;
    }
}
