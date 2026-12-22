using NovaCore.Inventory.Application.Features.Counts.Commands.CancelCount;

namespace NovaCore.Inventory.API.Endpoints.Counts.Admin;

public sealed class CancelCountEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Cancel Count API",
        "",
        "## User story",
        "As a stock manager, I cancel a stock count that I no longer want to apply.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:manage`.",
        "- Route values: `id`.",
        "- A count that is already completed or cancelled cannot be cancelled again.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/counts/{id:guid}/cancel", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CancelCountCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Counts (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.Manage)
        .WithSummary("Inventory_CancelCount")
        .WithDisplayName("Cancel Count API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
