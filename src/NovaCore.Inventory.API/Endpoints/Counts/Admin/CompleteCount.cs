using NovaCore.Inventory.Application.Features.Counts.Commands.CompleteCount;

namespace NovaCore.Inventory.API.Endpoints.Counts.Admin;

public sealed class CompleteCountEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Complete Count API",
        "",
        "## User story",
        "As a user with the right permission, I can complete count.",
        "",
        "## Notes",
        "- Requires permission `inventory-stock:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/counts/{id:guid}/complete", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CompleteCountCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Counts (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.Manage)
        .WithSummary("Inventory_CompleteCount")
        .WithDisplayName("Complete Count API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
