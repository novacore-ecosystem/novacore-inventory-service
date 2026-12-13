using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Catalog.Commands.UpsertStockItem;

public sealed class UpsertStockItemHandler(
    IStockTransaction stockTransaction,
    IStockStore stockStore,
    DefaultWarehouse defaultWarehouse) : ICommandHandler<UpsertStockItemCommand>
{
    public async Task Handle(
        UpsertStockItemCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await ApplyAsync(request, token),
            ct);
    }

    /// <summary>
    /// Copies the variant and opens its level when its stock is counted.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>True when the news was taken</returns>
    private async Task<bool> ApplyAsync(
        UpsertStockItemCommand request,
        CancellationToken ct)
    {
        Guid[] ids = [request.VariantId];
        var items = await stockStore.ListItemsAsync(ids, ct);
        var item = items.FirstOrDefault();
        if (item is null)
        {
            item = StockItem.Create(request.VariantId);
            stockStore.Add(item);
        }

        if (!item.Apply(request.Snapshot)) return false;
        if (!item.CountsStock) return true;

        var levels = await stockStore.ListLevelsAsync(ids, ct);
        if (levels.Count > 0) return true;

        var warehouse = await defaultWarehouse.EnsureAsync(ct);
        var level = StockLevel.Create(warehouse.Id, item.Id);
        stockStore.Add(level);

        return true;
    }
}
