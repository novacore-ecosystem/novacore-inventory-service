using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Reservations.Common;

namespace NovaCore.Inventory.Application.Features.Reservations.Queries.GetReservation;

public sealed class GetReservationHandler(
    IReservationStore reservationStore) : IQueryHandler<GetReservationQuery, ReservationDto>
{
    public async Task<ReservationDto> Handle(
        GetReservationQuery request,
        CancellationToken ct = default)
    {
        var reservation = await reservationStore.FindAsync(
            request.Reference,
            ct)
            ?? throw new NotFoundException(nameof(Reservation), request.Reference);

        var lines = reservation.Lines
            .Select(x => new ReservationLineDto(
                x.VariantId,
                x.WarehouseId,
                x.Quantity))
            .ToList();

        return new ReservationDto(
            reservation.Reference,
            reservation.Status,
            reservation.Reason,
            reservation.ClosedAt,
            lines);
    }
}
