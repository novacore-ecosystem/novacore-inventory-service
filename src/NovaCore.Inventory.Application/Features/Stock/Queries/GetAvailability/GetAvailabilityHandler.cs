using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Stock.Queries.GetAvailability;

public sealed class GetAvailabilityHandler(
    AvailabilityReader availabilityReader)
    : IQueryHandler<GetAvailabilityQuery, IReadOnlyDictionary<Guid, Availability>>
{
    public async Task<IReadOnlyDictionary<Guid, Availability>> Handle(
        GetAvailabilityQuery request,
        CancellationToken ct = default)
    {
        var availability = await availabilityReader.ReadAsync(
            request.VariantIds,
            ct);

        return availability;
    }
}
