namespace NovaCore.Inventory.Domain.Stock;

public sealed class StockItemComponent : BaseEntity<Guid>
{
    /// <summary>Bundle it belongs to.</summary>
    public Guid ItemId { get; private set; }
    /// <summary>Variant inside the bundle.</summary>
    public Guid ComponentVariantId { get; private set; }
    /// <summary>How many of it one bundle holds.</summary>
    public int Quantity { get; private set; }

    private StockItemComponent()
    {
    }

    /// <summary>
    /// Creates a line of a bundle.
    /// </summary>
    /// <param name="itemId">Bundle id</param>
    /// <param name="data">Data</param>
    /// <returns>The line</returns>
    internal static StockItemComponent Create(
        Guid itemId,
        ComponentData data)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ItemId = itemId,
            ComponentVariantId = data.VariantId,
            Quantity = data.Quantity,
        };
}
