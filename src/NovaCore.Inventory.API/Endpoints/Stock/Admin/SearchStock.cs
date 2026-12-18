using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Stock.Queries.SearchStock;

namespace NovaCore.Inventory.API.Endpoints.Stock.Admin;

public sealed class SearchStockEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Stock API",
        "",
        "## User story",
        "As a user with the right permission, I can search stock.",
        "",
        "## Notes",
        "- Requires permission `inventory-stock:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/stock", async (
            [FromQuery] string? text,
            [FromQuery] Guid? warehouseId,
            [FromQuery] bool? lowOnly,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var filter = new StockFilter(
                text,
                warehouseId,
                lowOnly ?? false,
                page ?? 1,
                pageSize ?? 20);
            var query = new SearchStockQuery(filter);
            var result = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<StockRow>>.Ok(result);
        })
        .WithTags("Stock (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.View)
        .WithSummary("Inventory_SearchStock")
        .WithDisplayName("Search Stock API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<StockRow>>>();
    }
}
