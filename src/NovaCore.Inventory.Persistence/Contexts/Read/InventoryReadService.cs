using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Persistence.Engine;

namespace NovaCore.Inventory.Persistence.Contexts.Read;

public sealed class InventoryReadService(
    InventoryDbContext context) : IInventoryReadService, IPersistenceService
{
    public async Task<PaginatedResult<StockRow>> SearchStockAsync(
        StockFilter filter,
        CancellationToken ct = default)
    {
        var levels = context.StockLevels.AsNoTracking();
        var items = context.StockItems
            .AsNoTracking()
            .Where(x => x.TracksStock && !x.IsRemoved);

        if (filter.WarehouseId is not null)
            levels = levels.Where(x => x.WarehouseId == filter.WarehouseId);
        if (filter.LowOnly)
            levels = levels.Where(x => x.ReorderPoint > 0 && x.OnHand - x.Reserved <= x.ReorderPoint);
        if (!string.IsNullOrWhiteSpace(filter.Text))
        {
            var pattern = LikePattern.Contains(filter.Text);
            items = items.Where(x => EF.Functions.ILike(x.ProductName, pattern)
                || EF.Functions.ILike(x.VariantName, pattern)
                || EF.Functions.ILike(x.Sku, pattern));
        }

        var rows =
            from level in levels
            join item in items on level.VariantId equals item.Id
            join warehouse in context.Warehouses on level.WarehouseId equals warehouse.Id
            orderby item.ProductName, item.VariantName, warehouse.Code, level.Id
            select new StockRow(
                item.Id,
                item.ProductId,
                item.Sku,
                item.ProductName,
                item.VariantName,
                warehouse.Id,
                warehouse.Code,
                level.OnHand,
                level.Reserved,
                level.ReorderPoint);

        return await rows.ToPageAsync(
            filter.Page,
            filter.PageSize,
            ct);
    }

    public async Task<PaginatedResult<StockMovement>> SearchMovementsAsync(
        MovementFilter filter,
        CancellationToken ct = default)
    {
        var query = context.StockMovements.AsNoTracking();
        if (filter.VariantId is not null)
            query = query.Where(x => x.VariantId == filter.VariantId);
        if (filter.WarehouseId is not null)
            query = query.Where(x => x.WarehouseId == filter.WarehouseId);
        if (!string.IsNullOrWhiteSpace(filter.Reference))
            query = query.Where(x => x.Reference == filter.Reference);

        return await query
            .OrderByDescending(x => x.OccurredAt)
            .ThenByDescending(x => x.Id)
            .ToPageAsync(
                filter.Page,
                filter.PageSize,
                ct);
    }

    public async Task<PaginatedResult<StockDocument>> SearchDocumentsAsync(
        DocumentFilter filter,
        CancellationToken ct = default)
    {
        var query = context.Documents.AsNoTracking();
        if (filter.Type is not null)
            query = query.Where(x => x.Type == filter.Type);
        if (filter.Status is not null)
            query = query.Where(x => x.Status == filter.Status);

        return await query
            .OrderByDescending(x => x.Id)
            .ToPageAsync(
                filter.Page,
                filter.PageSize,
                ct);
    }

    public async Task<PaginatedResult<StockCount>> SearchCountsAsync(
        CountFilter filter,
        CancellationToken ct = default)
    {
        var query = context.Counts.AsNoTracking();
        if (filter.Status is not null)
            query = query.Where(x => x.Status == filter.Status);

        return await query
            .OrderByDescending(x => x.Id)
            .ToPageAsync(
                filter.Page,
                filter.PageSize,
                ct);
    }
}
