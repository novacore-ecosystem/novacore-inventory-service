using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Warehouses.Commands.CreateWarehouse;
using NovaCore.Inventory.Domain.Warehouses;

namespace NovaCore.Inventory.API.Endpoints.Warehouses.Admin;

public sealed record CreateWarehouseRequest(
    string Code,
    string Name,
    string? Address);

public sealed class CreateWarehouseEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/warehouses",
                async (
                    [FromBody] CreateWarehouseRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateWarehouseCommand(
                        request.Code,
                        request.Name,
                        request.Address);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Warehouses (Admin)")
            .RequirePermissions(InventoryPermissions.Warehouse.Manage)
            .WithSummary("Inventory_CreateWarehouse")
            .WithDisplayName("Create Warehouse API")
            .Produces<ApiResponse<Guid>>();
    }
}
