using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Persistence.Engine;

namespace NovaCore.Inventory.Persistence.Contexts.Stores;

public sealed class StockDocumentStore(
    InventoryDbContext context) : IStockDocumentStore, IPersistenceService
{
    public async Task<StockDocument?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Documents
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public void Add(StockDocument stockDocument)
    {
        context.Documents.Add(stockDocument);
    }
}
