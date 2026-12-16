using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Counts.Commands.CompleteCount;

namespace NovaCore.Inventory.API.Endpoints.Counts.Admin;

public sealed class CompleteCountEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/counts/{id:guid}/complete",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CompleteCountCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Counts (Admin)")
            .RequirePermissions(InventoryPermissions.Stock.Manage)
            .WithSummary("Inventory_CompleteCount")
            .WithDisplayName("Complete Count API")
            .Produces<ApiResponse<bool>>();
    }
}
