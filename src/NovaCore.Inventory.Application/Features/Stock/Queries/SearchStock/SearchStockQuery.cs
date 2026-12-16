using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Stock.Queries.SearchStock;

public sealed record SearchStockQuery(
    StockFilter Filter) : IQuery<PaginatedResult<StockRow>>;
