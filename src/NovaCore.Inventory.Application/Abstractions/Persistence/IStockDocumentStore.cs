namespace NovaCore.Inventory.Application.Abstractions.Persistence;

public interface IStockDocumentStore
{
    /// <summary>
    /// Reads one with its lines, to show or change it.
    /// </summary>
    /// <param name="id">Document id</param>
    /// <returns>The entity, or null</returns>
    Task<StockDocument?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Marks one to be saved.
    /// </summary>
    /// <param name="stockDocument">StockDocument</param>
    void Add(StockDocument stockDocument);
}
