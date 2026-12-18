using NovaCore.Inventory.Application.Features.Documents.Commands.ConfirmDocument;

namespace NovaCore.Inventory.API.Endpoints.Documents.Admin;

public sealed class ConfirmDocumentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Confirm Document API",
        "",
        "## User story",
        "As a user with the right permission, I can confirm document.",
        "",
        "## Notes",
        "- Requires permission `inventory-stock:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/documents/{id:guid}/confirm", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ConfirmDocumentCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Documents (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.Manage)
        .WithSummary("Inventory_ConfirmDocument")
        .WithDisplayName("Confirm Document API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
