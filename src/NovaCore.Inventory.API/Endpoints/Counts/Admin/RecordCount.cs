using NovaCore.Inventory.Application.Features.Counts.Commands.RecordCount;

namespace NovaCore.Inventory.API.Endpoints.Counts.Admin;

public sealed record RecordCountRequest(IReadOnlyList<CountedQuantity>? Lines);

public sealed class RecordCountEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Record Count API",
        "",
        "## User story",
        "As a stock manager, I enter counted quantities into an open count.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:manage`.",
        "- Route values: `id`.",
        "- `lines` is required and each item is `variantId` and `counted` (not negative). The variant must be part of the count.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/counts/{id:guid}/lines", async (
            [FromRoute] Guid id,
            [FromBody] RecordCountRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RecordCountCommand(
                id,
                request.Lines ?? []);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Counts (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.Manage)
        .WithSummary("Inventory_RecordCount")
        .WithDisplayName("Record Count API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
