namespace NovaCore.Inventory.Application.Abstractions.Persistence;

public interface IStockCountStore
{
    /// <summary>
    /// Reads one with its lines, to show or change it.
    /// </summary>
    /// <param name="id">Count id</param>
    /// <returns>The entity, or null</returns>
    Task<StockCount?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Marks one to be saved.
    /// </summary>
    /// <param name="stockCount">StockCount</param>
    void Add(StockCount stockCount);
}
