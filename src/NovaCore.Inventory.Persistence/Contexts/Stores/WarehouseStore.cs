using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Persistence.Engine;

namespace NovaCore.Inventory.Persistence.Contexts.Stores;

public sealed class WarehouseStore(
    InventoryDbContext context) : IWarehouseStore, IPersistenceService
{
    public async Task<Warehouse?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.Warehouses
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Warehouse?> FindDefaultAsync(
        CancellationToken ct = default)
    {
        return await context.Warehouses
            .Where(x => x.IsDefault)
            .OrderBy(x => x.Code)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<Warehouse>> ListAsync(
        CancellationToken ct = default)
    {
        return await context.Warehouses
            .OrderBy(x => x.Code)
            .ToListAsync(ct);
    }

    public async Task<bool> IsCodeTakenAsync(
        string code,
        CancellationToken ct = default)
    {
        var upper = code
            .Trim()
            .ToUpperInvariant();

        return await context.Warehouses
            .AnyAsync(x => x.Code == upper, ct);
    }

    public void Add(Warehouse warehouse)
    {
        context.Warehouses.Add(warehouse);
    }
}
