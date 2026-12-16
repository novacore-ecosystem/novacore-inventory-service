using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Counts.Commands.RecordCount;

namespace NovaCore.Inventory.API.Endpoints.Counts.Admin;

public sealed record RecordCountRequest(IReadOnlyList<CountedQuantity>? Lines);

public sealed class RecordCountEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/counts/{id:guid}/lines",
                async (
                    [FromRoute] Guid id,
                    [FromBody] RecordCountRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RecordCountCommand(
                        id,
                        request.Lines ?? []);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Counts (Admin)")
            .RequirePermissions(InventoryPermissions.Stock.Manage)
            .WithSummary("Inventory_RecordCount")
            .WithDisplayName("Record Count API")
            .Produces<ApiResponse<bool>>();
    }
}
