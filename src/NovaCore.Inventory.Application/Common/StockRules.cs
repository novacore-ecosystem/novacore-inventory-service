using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Common;

/// <summary>
/// Checks shared by everything that changes quantities by hand.
/// </summary>
internal static class StockRules
{
    /// <summary>
    /// Refuses variants whose stock is not counted.
    /// </summary>
    /// <param name="stockStore">Store</param>
    /// <param name="variantIds">Variant ids</param>
    internal static async Task EnsureCountedAsync(
        IStockStore stockStore,
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct)
    {
        var items = await stockStore.ListItemsAsync(variantIds, ct);
        var countedIds = items
            .Where(x => x.CountsStock)
            .Select(x => x.Id)
            .ToHashSet();
        var others = variantIds
            .Where(x => !countedIds.Contains(x))
            .ToList();
        if (others.Count > 0)
            throw new BadRequestException($"Stock is not counted for: {string.Join(", ", others)}.");
    }

    /// <summary>
    /// Reads a warehouse that stock may move through.
    /// </summary>
    /// <param name="warehouseStore">Store</param>
    /// <param name="warehouseId">Warehouse id</param>
    /// <returns>The warehouse</returns>
    internal static async Task<Warehouse> RequireActiveWarehouseAsync(
        IWarehouseStore warehouseStore,
        Guid warehouseId,
        CancellationToken ct)
    {
        var warehouse = await warehouseStore.FindAsync(warehouseId, ct)
            ?? throw new NotFoundException(nameof(Warehouse), warehouseId);
        if (!warehouse.IsActive)
            throw new BadRequestException($"Warehouse {warehouse.Code} is not in use.");

        return warehouse;
    }
}
