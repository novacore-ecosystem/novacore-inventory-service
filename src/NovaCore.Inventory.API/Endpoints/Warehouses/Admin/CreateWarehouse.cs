using NovaCore.Inventory.Application.Features.Warehouses.Commands.CreateWarehouse;
using NovaCore.Inventory.Domain.Warehouses;

namespace NovaCore.Inventory.API.Endpoints.Warehouses.Admin;

public sealed record CreateWarehouseRequest(
    string Code,
    string Name,
    string? Address);

public sealed class CreateWarehouseEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Warehouse API",
        "",
        "## User story",
        "As a stock manager, I add a warehouse.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:warehouses:manage`.",
        "- `code` must be unique (409 when taken); the code, name and address have length limits.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/warehouses", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
