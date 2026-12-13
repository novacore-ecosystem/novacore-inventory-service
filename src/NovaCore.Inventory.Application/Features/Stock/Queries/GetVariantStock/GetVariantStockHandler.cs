using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Stock.Queries.GetVariantStock;

public sealed class GetVariantStockHandler(
    IStockStore stockStore,
    IWarehouseStore warehouseStore,
    AvailabilityReader availabilityReader) : IQueryHandler<GetVariantStockQuery, VariantStockDto>
{
    public async Task<VariantStockDto> Handle(
        GetVariantStockQuery request,
        CancellationToken ct = default)
    {
        Guid[] variantIds = [request.VariantId];
        var items = await stockStore.ListItemsAsync(variantIds, ct);
        if (items.Count == 0)
            throw new NotFoundException(nameof(StockItem), request.VariantId);

        var availability = await availabilityReader.ReadAsync(variantIds, ct);
        var levels = await stockStore.ListLevelsAsync(variantIds, ct);
        var warehouses = await warehouseStore.ListAsync(ct);
        var codes = warehouses.ToDictionary(x => x.Id, x => x.Code);

        var rows = levels
            .Select(x => new WarehouseStockDto(
                x.WarehouseId,
                codes.GetValueOrDefault(x.WarehouseId, string.Empty),
                x.OnHand,
                x.Reserved,
                x.Available,
                x.ReorderPoint))
            .OrderBy(x => x.WarehouseCode)
            .ToList();
        var total = availability[request.VariantId];

        return new VariantStockDto(
            request.VariantId,
            total.IsTracked,
            total.Quantity,
            rows);
    }
}
