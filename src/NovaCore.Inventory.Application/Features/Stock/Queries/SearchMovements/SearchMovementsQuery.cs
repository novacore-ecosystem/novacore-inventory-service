using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Stock.Queries.SearchMovements;

public sealed record MovementDto(
    Guid Id,
    Guid VariantId,
    Guid WarehouseId,
    MovementType Type,
    int Quantity,
    int OnHandAfter,
    int ReservedAfter,
    string Reference,
    string Note,
    DateTime OccurredAt);

public sealed record SearchMovementsQuery(
    MovementFilter Filter) : IQuery<PaginatedResult<MovementDto>>;
