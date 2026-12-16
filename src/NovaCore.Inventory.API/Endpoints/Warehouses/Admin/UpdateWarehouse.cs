using NovaCore.Inventory.Application.Common.Permissions;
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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/warehouses/{id:guid}",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
