namespace NovaCore.Inventory.Application.Abstractions.Persistence;

public sealed record StockFilter(
    string? Text = null,
    Guid? WarehouseId = null,
    bool LowOnly = false,
    int Page = 1,
    int PageSize = 20);

public sealed record StockRow(
    Guid VariantId,
    Guid ProductId,
    string Sku,
    string ProductName,
    string VariantName,
    Guid WarehouseId,
    string WarehouseCode,
    int OnHand,
    int Reserved,
    int ReorderPoint);

public sealed record MovementFilter(
    Guid? VariantId = null,
    Guid? WarehouseId = null,
    string? Reference = null,
    int Page = 1,
    int PageSize = 50);

public sealed record DocumentFilter(
    DocumentType? Type = null,
    DocumentStatus? Status = null,
    int Page = 1,
    int PageSize = 20);

public sealed record CountFilter(
    CountStatus? Status = null,
    int Page = 1,
    int PageSize = 20);
