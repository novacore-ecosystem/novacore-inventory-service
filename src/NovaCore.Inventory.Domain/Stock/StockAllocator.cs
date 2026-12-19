namespace NovaCore.Inventory.Domain.Stock;

/// <summary>
/// Decides which quantities a request takes, and from which warehouses
/// </summary>
public static class StockAllocator
{
    /// <summary>
    /// Turns what is bought into what has to be counted: bundles become their contents
    /// </summary>
    /// <param name="demands">What is bought</param>
    /// <param name="items">Known items by variant id, including bundle contents</param>
    /// <returns>Counted demands and the variants nothing is known about</returns>
    public static (IReadOnlyList<Demand> Counted, IReadOnlyList<Shortage> Unknown) Expand(
        IReadOnlyCollection<Demand> demands,
        IReadOnlyDictionary<Guid, StockItem> items)
    {
        if (demands.Any(x => x.Quantity <= 0))
            throw ExceptionFactory.InvalidRange("Quantities must be at least one.");

        var needed = demands
            .SelectMany(x => ToNeeded(x, items))
            .GroupBy(x => x.VariantId)
            .Select(x => new Demand(x.Key, x.Sum(d => d.Quantity)))
            .ToList();

        var unknown = needed
            .Where(x => !items.TryGetValue(
                x.VariantId,
                out var item) || item.IsRemoved)
            .Select(x => new Shortage(
                x.VariantId,
                x.Quantity,
                0))
            .ToList();
        var counted = needed
            .Where(x => items.TryGetValue(
                x.VariantId,
                out var item) && item.CountsStock)
            .ToList();

        return (counted, unknown);
    }

    /// <summary>
    /// Picks the warehouses, the default one first and then the fullest
    /// </summary>
    /// <param name="demands">Counted demands</param>
    /// <param name="levels">Levels of those variants in warehouses in use</param>
    /// <param name="defaultWarehouseId">Default warehouse</param>
    /// <returns>The plan</returns>
    public static AllocationPlan Allocate(
        IReadOnlyList<Demand> demands,
        IReadOnlyCollection<StockLevel> levels,
        Guid defaultWarehouseId)
    {
        var allocations = new List<Allocation>();
        var shortages = new List<Shortage>();
        foreach (var demand in demands)
        {
            var candidates = levels
                .Where(x => x.VariantId == demand.VariantId && x.Available > 0)
                .OrderByDescending(x => x.WarehouseId == defaultWarehouseId)
                .ThenByDescending(x => x.Available)
                .ToList();
            var available = candidates.Sum(x => x.Available);
            if (available < demand.Quantity)
            {
                shortages.Add(
                    new Shortage(
                        demand.VariantId,
                        demand.Quantity,
                        available));
                continue;
            }

            var remaining = demand.Quantity;
            foreach (var level in candidates)
            {
                if (remaining == 0) break;

                var taken = Math.Min(remaining, level.Available);
                allocations.Add(new Allocation(level, taken));
                remaining -= taken;
            }
        }

        return new AllocationPlan(allocations, shortages);
    }

    /// <summary>
    /// Lists the variants one line stands for
    /// </summary>
    /// <param name="demand">Demand</param>
    /// <param name="items">Items by variant id</param>
    /// <returns>A collection of demands</returns>
    private static IEnumerable<Demand> ToNeeded(
        Demand demand,
        IReadOnlyDictionary<Guid, StockItem> items)
    {
        if (!items.TryGetValue(demand.VariantId, out var item) || !item.IsBundle)
            return [demand];

        return item.Components
            .Select(x => new Demand(
                x.ComponentVariantId,
                x.Quantity * demand.Quantity));
    }
}
