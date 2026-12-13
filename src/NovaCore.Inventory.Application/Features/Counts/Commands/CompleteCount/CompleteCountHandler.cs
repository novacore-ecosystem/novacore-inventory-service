using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Counts.Commands.CompleteCount;

public sealed class CompleteCountHandler(
    IStockTransaction stockTransaction,
    IStockCountStore countStore,
    IStockStore stockStore,
    TimeProvider timeProvider) : ICommandHandler<CompleteCountCommand>
{
    public async Task Handle(
        CompleteCountCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await CompleteAsync(request, token),
            ct);
    }

    /// <summary>
    /// Applies the differences found to the current quantities.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> CompleteAsync(
        CompleteCountCommand request,
        CancellationToken ct)
    {
        var count = await countStore.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(StockCount), request.Id);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        count.Complete(now);

        var differing = count.Lines
            .Where(x => x.Difference != 0)
            .ToList();
        var book = await LevelBook.OpenAsync(
            stockStore,
            differing.Select(x => x.VariantId),
            ct);
        var context = new MovementContext(
            count.Number,
            now,
            count.Note);
        foreach (var line in differing)
        {
            var level = book.Get(count.WarehouseId, line.VariantId);
            var change = Math.Max(line.Difference, -level.OnHand);
            var movement = level.Correct(
                MovementType.Count,
                change,
                context);
            stockStore.Add(movement);
        }

        return true;
    }
}
