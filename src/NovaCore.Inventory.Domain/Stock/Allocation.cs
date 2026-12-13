namespace NovaCore.Inventory.Domain.Stock;

public sealed record Demand(
    Guid VariantId,
    int Quantity);

public sealed record Shortage(
    Guid VariantId,
    int Requested,
    int Available);

public sealed record Allocation(
    StockLevel Level,
    int Quantity);

public sealed record AllocationPlan(
    IReadOnlyList<Allocation> Allocations,
    IReadOnlyList<Shortage> Shortages)
{
    /// <summary>Whether everything asked for can be had.</summary>
    public bool IsComplete => Shortages.Count == 0;
}
