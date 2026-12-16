using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Stock.Commands.SetReorderPoint;

namespace NovaCore.Inventory.API.Endpoints.Stock.Admin;

public sealed record SetReorderPointRequest(
    Guid WarehouseId,
    int ReorderPoint);

public sealed class SetReorderPointEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/stock/variants/{variantId:guid}/reorder-point",
                async (
                    [FromRoute] Guid variantId,
                    [FromBody] SetReorderPointRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetReorderPointCommand(
                        variantId,
                        request.WarehouseId,
                        request.ReorderPoint);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Stock (Admin)")
            .RequirePermissions(InventoryPermissions.Stock.Manage)
            .WithSummary("Inventory_SetReorderPoint")
            .WithDisplayName("Set Reorder Point API")
            .Produces<ApiResponse<bool>>();
    }
}
