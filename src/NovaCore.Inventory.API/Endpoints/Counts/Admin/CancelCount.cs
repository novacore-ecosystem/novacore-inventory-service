using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Counts.Commands.CancelCount;

namespace NovaCore.Inventory.API.Endpoints.Counts.Admin;

public sealed class CancelCountEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/counts/{id:guid}/cancel",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CancelCountCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Counts (Admin)")
            .RequirePermissions(InventoryPermissions.Stock.Manage)
            .WithSummary("Inventory_CancelCount")
            .WithDisplayName("Cancel Count API")
            .Produces<ApiResponse<bool>>();
    }
}
