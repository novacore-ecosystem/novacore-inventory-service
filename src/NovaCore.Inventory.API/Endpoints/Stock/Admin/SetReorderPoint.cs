using NovaCore.Inventory.Application.Features.Stock.Commands.SetReorderPoint;

namespace NovaCore.Inventory.API.Endpoints.Stock.Admin;

public sealed record SetReorderPointRequest(
    Guid WarehouseId,
    int ReorderPoint);

public sealed class SetReorderPointEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Reorder Point API",
        "",
        "## User story",
        "As a stock manager, I set the stock level at which a variant counts as low in a warehouse.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:manage`.",
        "- Route values: `variantId`.",
        "- `reorderPoint` cannot be negative.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/stock/variants/{variantId:guid}/reorder-point", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
