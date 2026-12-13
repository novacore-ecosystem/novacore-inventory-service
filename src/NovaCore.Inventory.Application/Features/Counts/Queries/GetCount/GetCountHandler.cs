using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Counts.Common;

namespace NovaCore.Inventory.Application.Features.Counts.Queries.GetCount;

public sealed class GetCountHandler(
    IStockCountStore countStore) : IQueryHandler<GetCountQuery, CountDto>
{
    public async Task<CountDto> Handle(
        GetCountQuery request,
        CancellationToken ct = default)
    {
        var count = await countStore.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(StockCount), request.Id);

        return CountDto.From(count);
    }
}
