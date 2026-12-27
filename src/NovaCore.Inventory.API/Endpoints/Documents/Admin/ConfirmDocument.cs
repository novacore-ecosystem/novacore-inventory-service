using NovaCore.Inventory.Application.Features.Documents.Commands.ConfirmDocument;

namespace NovaCore.Inventory.API.Endpoints.Documents.Admin;

public sealed class ConfirmDocumentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Confirm Document API",
        "",
        "## User story",
        "As a stock manager, I confirm a draft document so it moves the stock.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:confirm`.",
        "- Route values: `id`.",
        "- A document that is already confirmed or cancelled cannot be confirmed.",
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
        .RequirePermissions(InventoryPermissions.Stock.Confirm)
        .WithSummary("Inventory_ConfirmDocument")
        .WithDisplayName("Confirm Document API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
