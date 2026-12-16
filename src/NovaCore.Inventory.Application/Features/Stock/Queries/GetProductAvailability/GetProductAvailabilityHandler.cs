using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Stock.Queries.GetProductAvailability;

public sealed class GetProductAvailabilityHandler(
    IStockStore stockStore,
    AvailabilityReader availabilityReader) : IQueryHandler<GetProductAvailabilityQuery, Availability>
{
    public async Task<Availability> Handle(
        GetProductAvailabilityQuery request,
        CancellationToken ct = default)
    {
        if (request.VariantId is { } variantId)
        {
            Guid[] asked = [variantId];
            var single = await availabilityReader.ReadAsync(asked, ct);

            return single[variantId];
        }

        var items = await stockStore.ListItemsByProductAsync(
            request.ProductId,
            ct);
        if (items.Count == 0) return new Availability(true, 0);

        var variantIds = items
            .Where(x => !x.IsRemoved)
            .Select(x => x.Id)
            .ToList();
        var availability = await availabilityReader.ReadAsync(variantIds, ct);
        var tracked = availability.Values
            .Where(x => x.IsTracked)
            .ToList();

        return tracked.Count == 0
            ? new Availability(false, 0)
            : new Availability(true, tracked.Sum(x => x.Quantity));
    }
}
