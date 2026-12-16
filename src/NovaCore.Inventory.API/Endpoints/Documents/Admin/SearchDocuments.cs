using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Documents.Common;
using NovaCore.Inventory.Application.Features.Documents.Queries.SearchDocuments;
using NovaCore.Inventory.Domain.Documents;

namespace NovaCore.Inventory.API.Endpoints.Documents.Admin;

public sealed class SearchDocumentsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/documents",
                async (
                    [FromQuery] DocumentType? type,
                    [FromQuery] DocumentStatus? status,
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var filter = new DocumentFilter(
                        type,
                        status,
                        page ?? 1,
                        pageSize ?? 20);
                    var query = new SearchDocumentsQuery(filter);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<PaginatedResult<DocumentDto>>.Ok(result);
                })
            .WithTags("Documents (Admin)")
            .RequirePermissions(InventoryPermissions.Stock.View)
            .WithSummary("Inventory_SearchDocuments")
            .WithDisplayName("Search Documents API")
            .Produces<ApiResponse<PaginatedResult<DocumentDto>>>();
    }
}
