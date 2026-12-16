namespace NovaCore.Inventory.Application.Features.Stock.Queries.GetVariantStock;

public sealed record WarehouseStockDto(
    Guid WarehouseId,
    string WarehouseCode,
    int OnHand,
    int Reserved,
    int Available,
    int ReorderPoint);

public sealed record VariantStockDto(
    Guid VariantId,
    bool IsTracked,
    int Available,
    IReadOnlyList<WarehouseStockDto> Warehouses);

public sealed record GetVariantStockQuery(
    Guid VariantId) : IQuery<VariantStockDto>;
