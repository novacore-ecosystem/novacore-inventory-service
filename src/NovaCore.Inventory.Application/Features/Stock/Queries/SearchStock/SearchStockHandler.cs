using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Stock.Queries.SearchStock;

public sealed class SearchStockHandler(
    IInventoryReadService readService) : IQueryHandler<SearchStockQuery, PaginatedResult<StockRow>>
{
    public async Task<PaginatedResult<StockRow>> Handle(
        SearchStockQuery request,
        CancellationToken ct = default)
    {
        var page = await readService.SearchStockAsync(request.Filter, ct);

        return page;
    }
}
