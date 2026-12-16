using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Persistence.Engine;

namespace NovaCore.Inventory.Persistence.Contexts.Stores;

public sealed class StockCountStore(
    InventoryDbContext context) : IStockCountStore, IPersistenceService
{
    public async Task<StockCount?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Counts
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public void Add(StockCount stockCount)
    {
        context.Counts.Add(stockCount);
    }
}
