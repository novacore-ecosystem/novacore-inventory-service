using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Common;

/// <summary>
/// Tells how many of each variant can be sold
/// </summary>
public sealed class AvailabilityReader(
    IStockStore stockStore,
    IWarehouseStore warehouseStore)
{
    /// <summary>
    /// Reads the availability of variants
    /// </summary>
    /// <param name="variantIds">Variant ids</param>
    /// <returns>Availability by variant id</returns>
    public async Task<IReadOnlyDictionary<Guid, Availability>> ReadAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct)
    {
        var asked = await stockStore.ListItemsAsync(variantIds, ct);
        var partIds = asked
            .SelectMany(x => x.Components)
            .Select(x => x.ComponentVariantId)
            .Distinct()
            .ToList();
        var parts = await stockStore.ListItemsAsync(partIds, ct);
        var partsById = parts.ToDictionary(x => x.Id);

        var warehouses = await warehouseStore.ListAsync(ct);
        var activeIds = warehouses
            .Where(x => x.IsActive)
            .Select(x => x.Id)
            .ToHashSet();
        var levels = await stockStore.ListLevelsAsync(
            [.. variantIds.Union(partIds)],
            ct);
        var available = levels
            .Where(x => activeIds.Contains(x.WarehouseId))
            .GroupBy(x => x.VariantId)
            .ToDictionary(x => x.Key, x => x.Sum(level => level.Available));

        var askedById = asked.ToDictionary(x => x.Id);

        return variantIds
            .Distinct()
            .ToDictionary(
                x => x,
                x => Availability.Of(
                    askedById.GetValueOrDefault(x),
                    partsById,
                    available));
    }
}
