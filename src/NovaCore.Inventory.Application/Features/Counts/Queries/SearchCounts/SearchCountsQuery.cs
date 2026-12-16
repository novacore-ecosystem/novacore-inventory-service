using NovaCore.Inventory.Application.Features.Counts.Common;

namespace NovaCore.Inventory.Application.Features.Counts.Queries.SearchCounts;

public sealed record SearchCountsQuery(
    CountFilter Filter) : IQuery<PaginatedResult<CountDto>>;
