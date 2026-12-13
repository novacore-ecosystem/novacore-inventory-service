using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Documents.Common;

namespace NovaCore.Inventory.Application.Features.Documents.Queries.SearchDocuments;

public sealed class SearchDocumentsHandler(
    IInventoryReadService readService) : IQueryHandler<SearchDocumentsQuery, PaginatedResult<DocumentDto>>
{
    public async Task<PaginatedResult<DocumentDto>> Handle(
        SearchDocumentsQuery request,
        CancellationToken ct = default)
    {
        var page = await readService.SearchDocumentsAsync(request.Filter, ct);
        var items = page.Items
            .Select(DocumentDto.From)
            .ToList();

        return PaginatedResult<DocumentDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
