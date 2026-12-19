namespace NovaCore.Inventory.Application.Features.Counts.Common;

public sealed record CountLineDto(
    Guid VariantId,
    int Expected,
    int? Counted,
    int Difference);

public sealed record CountDto(
    Guid Id,
    string Number,
    Guid WarehouseId,
    CountStatus Status,
    string Note,
    DateTime? CompletedAt,
    IReadOnlyList<CountLineDto> Lines)
{
    /// <summary>
    /// Shapes a count for the caller
    /// </summary>
    /// <param name="count">Count</param>
    /// <returns>The shape</returns>
    public static CountDto From(StockCount count)
    {
        var lines = count.Lines
            .OrderBy(x => x.Id)
            .Select(x => new CountLineDto(
                x.VariantId,
                x.Expected,
                x.Counted,
                x.Difference))
            .ToList();

        return new CountDto(
            count.Id,
            count.Number,
            count.WarehouseId,
            count.Status,
            count.Note,
            count.CompletedAt,
            lines);
    }
}
