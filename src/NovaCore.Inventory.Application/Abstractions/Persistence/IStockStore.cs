namespace NovaCore.Inventory.Application.Abstractions.Persistence;

public interface IStockStore
{
    /// <summary>
    /// Reads items with their contents.
    /// </summary>
    /// <param name="variantIds">Variant ids</param>
    /// <returns>A collection of the known items</returns>
    Task<IReadOnlyList<StockItem>> ListItemsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the items of a product.
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <returns>A collection of items</returns>
    Task<IReadOnlyList<StockItem>> ListItemsByProductAsync(
        Guid productId,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the levels of variants in every warehouse.
    /// </summary>
    /// <param name="variantIds">Variant ids</param>
    /// <returns>A collection of levels</returns>
    Task<IReadOnlyList<StockLevel>> ListLevelsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the levels of counted items in a warehouse.
    /// </summary>
    /// <param name="warehouseId">Warehouse id</param>
    /// <returns>A collection of levels</returns>
    Task<IReadOnlyList<StockLevel>> ListWarehouseLevelsAsync(
        Guid warehouseId,
        CancellationToken ct = default);

    /// <summary>
    /// Marks an item to be saved.
    /// </summary>
    /// <param name="item">Item</param>
    void Add(StockItem item);

    /// <summary>
    /// Marks a level to be saved.
    /// </summary>
    /// <param name="level">Level</param>
    void Add(StockLevel level);

    /// <summary>
    /// Marks a ledger entry to be saved.
    /// </summary>
    /// <param name="movement">Entry</param>
    void Add(StockMovement movement);
}
