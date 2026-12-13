using NovaCore.Inventory.Application.Features.Counts.Common;

namespace NovaCore.Inventory.Application.Features.Counts.Queries.GetCount;

public sealed record GetCountQuery(Guid Id) : IQuery<CountDto>;
