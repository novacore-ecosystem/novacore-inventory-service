using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Stock.Queries.SearchMovements;

public sealed class SearchMovementsHandler(
    IInventoryReadService readService) : IQueryHandler<SearchMovementsQuery, PaginatedResult<MovementDto>>
{
    public async Task<PaginatedResult<MovementDto>> Handle(
        SearchMovementsQuery request,
        CancellationToken ct = default)
    {
        var page = await readService.SearchMovementsAsync(request.Filter, ct);
        var items = page.Items
            .Select(ToDto)
            .ToList();

        return PaginatedResult<MovementDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }

    /// <summary>
    /// Shapes a ledger entry for the caller.
    /// </summary>
    /// <param name="movement">Entry</param>
    /// <returns>The shape</returns>
    private static MovementDto ToDto(StockMovement movement) => new(
        movement.Id,
        movement.VariantId,
        movement.WarehouseId,
        movement.Type,
        movement.Quantity,
        movement.OnHandAfter,
        movement.ReservedAfter,
        movement.Reference,
        movement.Note,
        movement.OccurredAt);
}
