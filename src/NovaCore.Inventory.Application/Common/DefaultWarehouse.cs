using Microsoft.Extensions.Options;

using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Common;

/// <summary>
/// Gives every database a warehouse to work with
/// </summary>
public sealed class DefaultWarehouse(
    IWarehouseStore warehouseStore,
    IOptions<InventorySettings> settings)
{
    /// <summary>
    /// Reads the default warehouse, creating it when there is none; the caller saves
    /// </summary>
    /// <returns>The warehouse</returns>
    public async Task<Warehouse> EnsureAsync(CancellationToken ct)
    {
        var existing = await warehouseStore.FindDefaultAsync(ct);
        if (existing is not null) return existing;

        var warehouse = Warehouse.Create(
            settings.Value.DefaultWarehouseCode,
            settings.Value.DefaultWarehouseName);
        warehouse.MarkDefault(true);
        warehouseStore.Add(warehouse);

        return warehouse;
    }
}
