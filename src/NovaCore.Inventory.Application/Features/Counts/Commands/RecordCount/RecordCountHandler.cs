using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Counts.Commands.RecordCount;

public sealed class RecordCountHandler(
    IStockTransaction stockTransaction,
    IStockCountStore countStore) : ICommandHandler<RecordCountCommand>
{
    public async Task Handle(
        RecordCountCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await RecordAsync(request, token),
            ct);
    }

    /// <summary>
    /// Writes down what was found.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> RecordAsync(
        RecordCountCommand request,
        CancellationToken ct)
    {
        var count = await countStore.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(StockCount), request.Id);

        foreach (var line in request.Lines)
            count.Record(line.VariantId, line.Counted);

        return true;
    }
}
