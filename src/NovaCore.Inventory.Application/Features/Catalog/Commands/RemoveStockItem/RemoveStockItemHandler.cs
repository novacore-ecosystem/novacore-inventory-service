using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Catalog.Commands.RemoveStockItem;

public sealed class RemoveStockItemHandler(
    IStockTransaction stockTransaction,
    IStockStore stockStore) : ICommandHandler<RemoveStockItemCommand>
{
    public async Task Handle(
        RemoveStockItemCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await RemoveAsync(request, token),
            ct);
    }

    /// <summary>
    /// Marks the variant gone, remembering it even when it was never seen.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> RemoveAsync(
        RemoveStockItemCommand request,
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

        item.Remove(request.ProductId, request.RemovedAt);

        return true;
    }
}
