using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Counts.Common;

namespace NovaCore.Inventory.Application.Features.Counts.Queries.SearchCounts;

public sealed class SearchCountsHandler(
    IInventoryReadService readService) : IQueryHandler<SearchCountsQuery, PaginatedResult<CountDto>>
{
    public async Task<PaginatedResult<CountDto>> Handle(
        SearchCountsQuery request,
        CancellationToken ct = default)
    {
        var page = await readService.SearchCountsAsync(request.Filter, ct);
        var items = page.Items
            .Select(CountDto.From)
            .ToList();

        return PaginatedResult<CountDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
