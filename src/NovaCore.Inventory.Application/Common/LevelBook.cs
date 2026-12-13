using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Common;

/// <summary>
/// The levels a change touches, opening the ones that do not exist yet.
/// </summary>
internal sealed class LevelBook
{
    private readonly IStockStore _stockStore;
    private readonly List<StockLevel> _levels;

    private LevelBook(
        IStockStore stockStore,
        IReadOnlyList<StockLevel> levels)
    {
        _stockStore = stockStore;
        _levels = [.. levels];
    }

    /// <summary>
    /// Reads the levels of the variants.
    /// </summary>
    /// <param name="stockStore">Store</param>
    /// <param name="variantIds">Variant ids</param>
    /// <returns>The book</returns>
    internal static async Task<LevelBook> OpenAsync(
        IStockStore stockStore,
        IEnumerable<Guid> variantIds,
        CancellationToken ct)
    {
        var ids = variantIds
            .Distinct()
            .ToList();
        var levels = await stockStore.ListLevelsAsync(ids, ct);

        return new LevelBook(stockStore, levels);
    }

    /// <summary>
    /// Takes the level of a variant in a warehouse.
    /// </summary>
    /// <param name="warehouseId">Warehouse id</param>
    /// <param name="variantId">Variant id</param>
    /// <returns>The level</returns>
    internal StockLevel Get(
        Guid warehouseId,
        Guid variantId)
    {
        var level = _levels.FirstOrDefault(x => x.WarehouseId == warehouseId && x.VariantId == variantId);
        if (level is not null) return level;

        level = StockLevel.Create(warehouseId, variantId);
        _stockStore.Add(level);
        _levels.Add(level);

        return level;
    }
}
