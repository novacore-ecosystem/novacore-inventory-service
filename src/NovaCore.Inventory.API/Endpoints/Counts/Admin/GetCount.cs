using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Counts.Common;
using NovaCore.Inventory.Application.Features.Counts.Queries.GetCount;

namespace NovaCore.Inventory.API.Endpoints.Counts.Admin;

public sealed class GetCountEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/counts/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetCountQuery(id);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<CountDto>.Ok(result);
                })
            .WithTags("Counts (Admin)")
            .RequirePermissions(InventoryPermissions.Stock.View)
            .WithSummary("Inventory_GetCount")
            .WithDisplayName("Get Count API")
            .Produces<ApiResponse<CountDto>>();
    }
}
