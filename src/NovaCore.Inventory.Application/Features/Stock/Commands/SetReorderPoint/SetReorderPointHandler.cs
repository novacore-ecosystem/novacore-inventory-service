using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Stock.Commands.SetReorderPoint;

public sealed class SetReorderPointHandler(
    IStockTransaction stockTransaction,
    IStockStore stockStore,
    IWarehouseStore warehouseStore) : ICommandHandler<SetReorderPointCommand>
{
    public async Task Handle(
        SetReorderPointCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await SetAsync(request, token),
            ct);
    }

    /// <summary>
    /// Sets the threshold on the level, opening the level when needed.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> SetAsync(
        SetReorderPointCommand request,
        CancellationToken ct)
    {
        var warehouse = await warehouseStore.FindAsync(request.WarehouseId, ct)
            ?? throw new NotFoundException(nameof(Warehouse), request.WarehouseId);

        Guid[] ids = [request.VariantId];
        await StockRules.EnsureCountedAsync(
            stockStore,
            ids,
            ct);

        var book = await LevelBook.OpenAsync(
            stockStore,
            ids,
            ct);
        var level = book.Get(warehouse.Id, request.VariantId);
        level.SetReorderPoint(request.ReorderPoint);

        return true;
    }
}
