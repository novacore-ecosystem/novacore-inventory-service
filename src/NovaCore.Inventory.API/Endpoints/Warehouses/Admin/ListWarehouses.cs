using NovaCore.Inventory.Application.Features.Warehouses.Common;
using NovaCore.Inventory.Application.Features.Warehouses.Queries.GetWarehouses;
using NovaCore.Inventory.Domain.Warehouses;

namespace NovaCore.Inventory.API.Endpoints.Warehouses.Admin;

public sealed class ListWarehousesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Warehouses API",
        "",
        "## User story",
        "As a user with the right permission, I can list warehouses.",
        "",
        "## Notes",
        "- Requires permission `inventory-warehouse:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/warehouses", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetWarehousesQuery();
            var result = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<WarehouseDto>>.Ok(result);
        })
        .WithTags("Warehouses (Admin)")
        .RequirePermissions(InventoryPermissions.Warehouse.View)
        .WithSummary("Inventory_ListWarehouses")
        .WithDisplayName("List Warehouses API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<WarehouseDto>>>();
    }
}
