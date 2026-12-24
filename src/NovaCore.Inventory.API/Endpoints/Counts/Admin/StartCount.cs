using NovaCore.Inventory.Application.Features.Counts.Commands.StartCount;

namespace NovaCore.Inventory.API.Endpoints.Counts.Admin;

public sealed record StartCountRequest(
    Guid WarehouseId,
    string? Note,
    IReadOnlyList<Guid>? VariantIds);

public sealed class StartCountEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Start Count API",
        "",
        "## User story",
        "As a stock manager, I open a stock count for a warehouse.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:manage`.",
        "- `variantIds` limits the count to those variants; leave it empty to count everything stocked there. `note` has a length limit.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/counts", async (
            [FromBody] StartCountRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new StartCountCommand(
                request.WarehouseId,
                request.Note,
                request.VariantIds ?? []);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Counts (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.Manage)
        .WithSummary("Inventory_StartCount")
        .WithDisplayName("Start Count API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
