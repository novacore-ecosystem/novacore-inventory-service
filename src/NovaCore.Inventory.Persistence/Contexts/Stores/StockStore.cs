using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Persistence.Engine;

namespace NovaCore.Inventory.Persistence.Contexts.Stores;

public sealed class StockStore(
    InventoryDbContext context) : IStockStore, IPersistenceService
{
    public async Task<IReadOnlyList<StockItem>> ListItemsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default)
    {
        if (variantIds.Count == 0) return [];

        return await context.StockItems
            .Where(x => variantIds.Contains(x.Id))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<StockItem>> ListItemsByProductAsync(
        Guid productId,
        CancellationToken ct = default)
    {
        return await context.StockItems
            .Where(x => x.ProductId == productId)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<StockLevel>> ListLevelsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default)
    {
        if (variantIds.Count == 0) return [];

        return await context.StockLevels
            .Where(x => variantIds.Contains(x.VariantId))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<StockLevel>> ListWarehouseLevelsAsync(
        Guid warehouseId,
        CancellationToken ct = default)
    {
        var counted = context.StockItems
            .Where(x => x.TracksStock && !x.IsRemoved && x.Components.Count == 0);

        return await context.StockLevels
            .Where(x => x.WarehouseId == warehouseId && counted.Any(item => item.Id == x.VariantId))
            .ToListAsync(ct);
    }

    public void Add(StockItem item)
    {
        context.StockItems.Add(item);
    }
    public void Add(StockLevel level)
    {
        context.StockLevels.Add(level);
    }
    public void Add(StockMovement movement)
    {
        context.StockMovements.Add(movement);
    }
}
