using NovaCore.Inventory.Application.Features.Documents.Commands.CancelDocument;

namespace NovaCore.Inventory.API.Endpoints.Documents.Admin;

public sealed class CancelDocumentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Cancel Document API",
        "",
        "## User story",
        "As a user with the right permission, I can cancel document.",
        "",
        "## Notes",
        "- Requires permission `inventory-stock:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/documents/{id:guid}/cancel", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CancelDocumentCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Documents (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.Manage)
        .WithSummary("Inventory_CancelDocument")
        .WithDisplayName("Cancel Document API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
