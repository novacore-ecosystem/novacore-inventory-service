namespace NovaCore.Inventory.Application.Features.Stock.Queries.GetProductAvailability;

public sealed record GetProductAvailabilityQuery(
    Guid ProductId,
    Guid? VariantId) : IQuery<Availability>;
