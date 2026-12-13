using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Documents.Common;
using NovaCore.Inventory.Application.Features.Documents.Queries.GetDocument;

namespace NovaCore.Inventory.API.Endpoints.Documents;

public sealed class GetDocumentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/documents/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetDocumentQuery(id);
            var result = await sender.Send(query, ct);
            return ApiResponse<DocumentDto>.Ok(result);
        })
        .WithTags("Documents")
        .RequirePermissions(InventoryPermissions.Stock.View)
        .WithSummary("Inventory_GetDocument")
        .WithDisplayName("Get Document API")
        .Produces<ApiResponse<DocumentDto>>();
    }
}
