namespace NovaCore.Inventory.Application.Features.Documents.Common;

public sealed record DocumentLineDto(
    Guid VariantId,
    int Quantity,
    decimal? UnitCost);

public sealed record DocumentDto(
    Guid Id,
    string Number,
    DocumentType Type,
    DocumentStatus Status,
    Guid WarehouseId,
    Guid? TargetWarehouseId,
    string Note,
    DateTime? ConfirmedAt,
    IReadOnlyList<DocumentLineDto> Lines)
{
    /// <summary>
    /// Shapes a document for the caller
    /// </summary>
    /// <param name="document">Document</param>
    /// <returns>The shape</returns>
    public static DocumentDto From(StockDocument document)
    {
        var lines = document.Lines
            .OrderBy(x => x.Id)
            .Select(x => new DocumentLineDto(
                x.VariantId,
                x.Quantity,
                x.UnitCost))
            .ToList();

        return new DocumentDto(
            document.Id,
            document.Number,
            document.Type,
            document.Status,
            document.WarehouseId,
            document.TargetWarehouseId,
            document.Note,
            document.ConfirmedAt,
            lines);
    }
}
