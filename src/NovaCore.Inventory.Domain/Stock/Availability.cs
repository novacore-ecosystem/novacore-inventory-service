namespace NovaCore.Inventory.Domain.Stock;

public sealed record Availability(
    bool IsTracked,
    int Quantity)
{
    /// <summary>
    /// How many of a variant can be sold; a bundle is limited by its scarcest counted part
    /// </summary>
    /// <param name="item">Item, or null when the variant is unknown</param>
    /// <param name="parts">Items of the bundle contents by variant id</param>
    /// <param name="available">Sellable quantity by variant id</param>
    /// <returns>The availability</returns>
    public static Availability Of(
        StockItem? item,
        IReadOnlyDictionary<Guid, StockItem> parts,
        IReadOnlyDictionary<Guid, int> available)
    {
        if (item is null || item.IsRemoved) return new(true, 0);
        if (!item.IsBundle)
            return item.TracksStock
                ? new(true, available.GetValueOrDefault(item.Id))
                : new(false, 0);

        var limits = item.Components
            .Where(x => parts.TryGetValue(
                x.ComponentVariantId,
                out var part) && part.CountsStock)
            .Select(x => available.GetValueOrDefault(x.ComponentVariantId) / x.Quantity)
            .ToList();

        return limits.Count == 0
            ? new(false, 0)
            : new(true, limits.Min());
    }
}
