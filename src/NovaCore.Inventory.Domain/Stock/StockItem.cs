namespace NovaCore.Inventory.Domain.Stock;

/// <summary>
/// What this service knows about a sellable variant; its id is the variant id.
/// </summary>
public sealed class StockItem : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest SKU.</summary>
    public const int MaxSkuLength = 100;
    /// <summary>Longest product or variant name.</summary>
    public const int MaxNameLength = 300;

    /// <summary>Product it belongs to.</summary>
    public Guid ProductId { get; private set; }
    /// <summary>Stock keeping unit.</summary>
    public string Sku { get; private set; } = string.Empty;
    /// <summary>Name of the product.</summary>
    public string ProductName { get; private set; } = string.Empty;
    /// <summary>Name of the variant.</summary>
    public string VariantName { get; private set; } = string.Empty;
    /// <summary>Whether quantities are counted.</summary>
    public bool TracksStock { get; private set; }
    /// <summary>Whether it is on sale.</summary>
    public bool IsActive { get; private set; }
    /// <summary>Whether the variant no longer exists.</summary>
    public bool IsRemoved { get; private set; }
    /// <summary>Time of the newest change applied.</summary>
    public DateTime SourceChangedAt { get; private set; }
    /// <summary>Contents when it is a bundle.</summary>
    public ICollection<StockItemComponent> Components { get; private set; } = [];
    /// <summary>Whether it is made of other variants.</summary>
    public bool IsBundle => Components.Count > 0;
    /// <summary>Whether it has a quantity of its own.</summary>
    public bool CountsStock => TracksStock && !IsRemoved && !IsBundle;

    private StockItem()
    {
    }

    #region Catalog

    // Copies what the product side says, ignoring news older than what is known.

    /// <summary>
    /// Creates an empty item for a variant.
    /// </summary>
    /// <param name="variantId">Variant id</param>
    /// <returns>The item</returns>
    public static StockItem Create(Guid variantId) => new() { Id = variantId };

    /// <summary>
    /// Takes over the state of the variant.
    /// </summary>
    /// <param name="snapshot">Snapshot</param>
    /// <returns>False when the news is out of date</returns>
    public bool Apply(ItemSnapshot snapshot)
    {
        if (IsRemoved || snapshot.ChangedAt < SourceChangedAt)
            return false;

        ProductId = snapshot.ProductId;
        Sku = Guard.Optional(
            snapshot.Sku,
            MaxSkuLength,
            "Sku");
        ProductName = Guard.Optional(
            snapshot.ProductName,
            MaxNameLength,
            "ProductName");
        VariantName = Guard.Optional(
            snapshot.VariantName,
            MaxNameLength,
            "VariantName");
        TracksStock = snapshot.TracksStock;
        IsActive = snapshot.IsActive;
        SourceChangedAt = snapshot.ChangedAt;
        if (!HasSameComponents(snapshot.Components))
            ReplaceComponents(snapshot.Components);

        return true;
    }

    /// <summary>
    /// Forgets the variant while keeping its history.
    /// </summary>
    /// <param name="productId">Product id</param>
    /// <param name="removedAt">When it was removed</param>
    public void Remove(
        Guid productId,
        DateTime removedAt)
    {
        ProductId = productId;
        IsRemoved = true;
        IsActive = false;
        SourceChangedAt = removedAt;
        Components.Clear();
    }

    #endregion

    /// <summary>
    /// Whether the contents are already as given.
    /// </summary>
    /// <param name="components">Components</param>
    /// <returns>True when nothing changes</returns>
    private bool HasSameComponents(IReadOnlyList<ComponentData> components)
        => components.Count == Components.Count
            && components.All(data => Components.Any(x => x.ComponentVariantId == data.VariantId && x.Quantity == data.Quantity));

    /// <summary>
    /// Replaces the contents.
    /// </summary>
    /// <param name="components">Components</param>
    private void ReplaceComponents(IReadOnlyList<ComponentData> components)
    {
        Components.Clear();
        foreach (var component in components)
            Components.Add(StockItemComponent.Create(Id, component));
    }
}
