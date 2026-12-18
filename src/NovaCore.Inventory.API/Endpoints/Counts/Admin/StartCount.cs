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
        "As a user with the right permission, I can start count.",
        "",
        "## Notes",
        "- Requires permission `inventory-stock:manage`.",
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
