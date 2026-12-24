using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Stock.Queries.SearchMovements;

namespace NovaCore.Inventory.API.Endpoints.Stock.Admin;

public sealed class SearchMovementsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Movements API",
        "",
        "## User story",
        "As a stock manager, I review the history of stock movements.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:view`.",
        "- Filter by `variantId`, `warehouseId`, `type` and `reference`. `page` starts at 1.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/stock/movements", async (
            [FromQuery] Guid? variantId,
            [FromQuery] Guid? warehouseId,
            [FromQuery] string? reference,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var filter = new MovementFilter(
                variantId,
                warehouseId,
                reference,
                page ?? 1,
                pageSize ?? 50);
            var query = new SearchMovementsQuery(filter);
            var result = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<MovementDto>>.Ok(result);
        })
        .WithTags("Stock (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.View)
        .WithSummary("Inventory_SearchMovements")
        .WithDisplayName("Search Movements API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<MovementDto>>>();
    }
}
