using NovaCore.Inventory.Application.Features.Warehouses.Commands.UpdateWarehouse;
using NovaCore.Inventory.Domain.Warehouses;

namespace NovaCore.Inventory.API.Endpoints.Warehouses.Admin;

public sealed record UpdateWarehouseRequest(
    string Name,
    string? Address,
    bool IsActive,
    bool IsDefault);

public sealed class UpdateWarehouseEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Warehouse API",
        "",
        "## User story",
        "As a user with the right permission, I can update warehouse.",
        "",
        "## Notes",
        "- Requires permission `inventory-warehouse:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/warehouses/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateWarehouseRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateWarehouseCommand(
                id,
                request.Name,
                request.Address,
                request.IsActive,
                request.IsDefault);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Warehouses (Admin)")
        .RequirePermissions(InventoryPermissions.Warehouse.Manage)
        .WithSummary("Inventory_UpdateWarehouse")
        .WithDisplayName("Update Warehouse API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
