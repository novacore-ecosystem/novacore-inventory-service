using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Documents.Common;

/// <summary>
/// Moves the stock a confirmed document describes
/// </summary>
/// <remarks>
/// Expects to run inside a stock transaction, which saves.
/// </remarks>
public sealed class DocumentPoster(
    IStockStore stockStore,
    IWarehouseStore warehouseStore,
    TimeProvider timeProvider)
{
    /// <summary>
    /// Confirms the document and changes the levels
    /// </summary>
    /// <param name="document">Document</param>
    public async Task PostAsync(
        StockDocument document,
        CancellationToken ct)
    {
        await EnsureAllowedAsync(document, ct);

        var variantIds = document.Lines
            .Select(x => x.VariantId)
            .ToList();
        var book = await LevelBook.OpenAsync(
            stockStore,
            variantIds,
            ct);
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var context = new MovementContext(
            document.Number,
            now,
            document.Note);

        foreach (var line in document.Lines)
            Move(
                document,
                line,
                book,
                context);

        document.Confirm(now);
    }

    /// <summary>
    /// Refuses warehouses out of use and variants that are not counted
    /// </summary>
    /// <param name="document">Document</param>
    public async Task EnsureAllowedAsync(
        StockDocument document,
        CancellationToken ct)
    {
        await StockRules.RequireActiveWarehouseAsync(
            warehouseStore,
            document.WarehouseId,
            ct);
        if (document.TargetWarehouseId is { } targetId)
            await StockRules.RequireActiveWarehouseAsync(
                warehouseStore,
                targetId,
                ct);

        var variantIds = document.Lines
            .Select(x => x.VariantId)
            .ToList();
        await StockRules.EnsureCountedAsync(
            stockStore,
            variantIds,
            ct);
    }

    /// <summary>
    /// Changes the levels for one line
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="line">Line</param>
    /// <param name="book">Levels</param>
    /// <param name="context">Ledger context</param>
    private void Move(
        StockDocument document,
        StockDocumentLine line,
        LevelBook book,
        MovementContext context)
    {
        var level = book.Get(document.WarehouseId, line.VariantId);
        switch (document.Type)
        {
            case DocumentType.Receipt:
                stockStore.Add(level.Add(
                    MovementType.Receipt,
                    line.Quantity,
                    context));
                break;
            case DocumentType.Issue:
                stockStore.Add(level.Remove(
                    MovementType.Issue,
                    line.Quantity,
                    context));
                break;
            case DocumentType.Transfer:
                var target = book.Get(
                    document.TargetWarehouseId!.Value,
                    line.VariantId);
                stockStore.Add(level.Remove(
                    MovementType.TransferOut,
                    line.Quantity,
                    context));
                stockStore.Add(target.Add(
                    MovementType.TransferIn,
                    line.Quantity,
                    context));
                break;
            default:
                stockStore.Add(level.Correct(
                    MovementType.Adjustment,
                    line.Quantity,
                    context));
                break;
        }
    }
}
