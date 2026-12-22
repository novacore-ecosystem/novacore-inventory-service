using NovaCore.Inventory.Application.Features.Documents.Common;
using NovaCore.Inventory.Application.Features.Documents.Queries.GetDocument;

namespace NovaCore.Inventory.API.Endpoints.Documents.Admin;

public sealed class GetDocumentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Document API",
        "",
        "## User story",
        "As a stock manager, I read one stock document with its lines.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/documents/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetDocumentQuery(id);
            var result = await sender.Send(query, ct);
            return ApiResponse<DocumentDto>.Ok(result);
        })
        .WithTags("Documents (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.View)
        .WithSummary("Inventory_GetDocument")
        .WithDisplayName("Get Document API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<DocumentDto>>();
    }
}
