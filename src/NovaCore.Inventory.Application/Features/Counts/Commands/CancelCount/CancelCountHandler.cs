using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Counts.Commands.CancelCount;

public sealed class CancelCountHandler(
    IStockTransaction stockTransaction,
    IStockCountStore countStore) : ICommandHandler<CancelCountCommand>
{
    public async Task Handle(
        CancelCountCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await CancelAsync(request, token),
            ct);
    }

    /// <summary>
    /// Drops an open count.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> CancelAsync(
        CancelCountCommand request,
        CancellationToken ct)
    {
        var count = await countStore.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(StockCount), request.Id);

        count.Cancel();

        return true;
    }
}
