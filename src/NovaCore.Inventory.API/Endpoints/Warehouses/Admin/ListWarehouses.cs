using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Warehouses.Common;
using NovaCore.Inventory.Application.Features.Warehouses.Queries.GetWarehouses;
using NovaCore.Inventory.Domain.Warehouses;

namespace NovaCore.Inventory.API.Endpoints.Warehouses.Admin;

public sealed class ListWarehousesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/warehouses",
                async (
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
            .Produces<ApiResponse<IReadOnlyList<WarehouseDto>>>();
    }
}
