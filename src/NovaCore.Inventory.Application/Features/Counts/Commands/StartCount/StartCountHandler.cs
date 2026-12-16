using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Counts.Commands.StartCount;

public sealed class StartCountHandler(
    IStockTransaction stockTransaction,
    IStockStore stockStore,
    IWarehouseStore warehouseStore,
    IStockCountStore countStore) : ICommandHandler<StartCountCommand, Guid>
{
    public async Task<Guid> Handle(
        StartCountCommand request,
        CancellationToken ct = default)
    {
        var id = await stockTransaction.RunAsync(
            async token => await StartAsync(request, token),
            ct);

        return id;
    }

    /// <summary>
    /// Opens a count of the listed variants, or of everything the warehouse holds
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Id of the count</returns>
    private async Task<Guid> StartAsync(
        StartCountCommand request,
        CancellationToken ct)
    {
        await StockRules.RequireActiveWarehouseAsync(
            warehouseStore,
            request.WarehouseId,
            ct);

        var levels = await stockStore.ListWarehouseLevelsAsync(
            request.WarehouseId,
            ct);
        var onHand = levels.ToDictionary(x => x.VariantId, x => x.OnHand);

        var expected = onHand;
        if (request.VariantIds.Count > 0)
        {
            var variantIds = request.VariantIds
                .Distinct()
                .ToList();
            await StockRules.EnsureCountedAsync(
                stockStore,
                variantIds,
                ct);
            expected = variantIds.ToDictionary(
                x => x,
                x => onHand.GetValueOrDefault(x));
        }

        var count = StockCount.Start(
            request.WarehouseId,
            request.Note,
            expected);
        countStore.Add(count);

        return count.Id;
    }
}
