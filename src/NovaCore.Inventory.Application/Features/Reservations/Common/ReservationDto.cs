namespace NovaCore.Inventory.Application.Features.Reservations.Common;

public sealed record ReservationLineDto(
    Guid VariantId,
    Guid WarehouseId,
    int Quantity);

public sealed record ReservationDto(
    string Reference,
    ReservationStatus Status,
    string Reason,
    DateTime? ClosedAt,
    IReadOnlyList<ReservationLineDto> Lines);
