using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Catalog.Commands.RemoveProductStock;

public sealed class RemoveProductStockHandler(
    IStockTransaction stockTransaction,
    IStockStore stockStore) : ICommandHandler<RemoveProductStockCommand>
{
    public async Task Handle(
        RemoveProductStockCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await RemoveAsync(request, token),
            ct);
    }

    /// <summary>
    /// Marks every known variant of the product gone
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>How many variants there were</returns>
    private async Task<int> RemoveAsync(
        RemoveProductStockCommand request,
        CancellationToken ct)
    {
        var items = await stockStore.ListItemsByProductAsync(
            request.ProductId,
            ct);
        foreach (var item in items)
            item.Remove(request.ProductId, request.RemovedAt);

        return items.Count;
    }
}
