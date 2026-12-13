namespace NovaCore.Inventory.Application.Features.Stock.Queries.GetAvailability;

public sealed record GetAvailabilityQuery(IReadOnlyList<Guid> VariantIds)
    : IQuery<IReadOnlyDictionary<Guid, Availability>>;
