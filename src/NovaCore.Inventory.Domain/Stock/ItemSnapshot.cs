namespace NovaCore.Inventory.Domain.Stock;

public sealed record ComponentData(
    Guid VariantId,
    int Quantity);

public sealed record ItemSnapshot(
    Guid ProductId,
    string Sku,
    string ProductName,
    string VariantName,
    bool TracksStock,
    bool IsActive,
    IReadOnlyList<ComponentData> Components,
    DateTime ChangedAt);
