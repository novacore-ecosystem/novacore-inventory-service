using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Counts.Common;
using NovaCore.Inventory.Application.Features.Counts.Queries.SearchCounts;
using NovaCore.Inventory.Domain.Counts;

namespace NovaCore.Inventory.API.Endpoints.Counts.Admin;

public sealed class SearchCountsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Search Counts API",
        "",
        "## User story",
        "As a stock manager, I find stock counts by warehouse and status.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:view`.",
        "- `page` starts at 1.",
        "",
        "## Values",
        "- `status`: `Open` | `Completed` | `Cancelled`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/counts", async (
            [FromQuery] CountStatus? status,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var filter = new CountFilter(
                status,
                page ?? 1,
                pageSize ?? 20);
            var query = new SearchCountsQuery(filter);
            var result = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<CountDto>>.Ok(result);
        })
        .WithTags("Counts (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.View)
        .WithSummary("Inventory_SearchCounts")
        .WithDisplayName("Search Counts API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<CountDto>>>();
    }
}
