using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Reservations.Commands.ReleaseReservation;

public sealed class ReleaseReservationHandler(
    IStockTransaction stockTransaction,
    IReservationStore reservationStore,
    ReservationDesk reservationDesk) : ICommandHandler<ReleaseReservationCommand>
{
    public async Task Handle(
        ReleaseReservationCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await ReleaseAsync(request, token),
            ct);
    }

    /// <summary>
    /// Gives back what is still set aside; releasing again changes nothing
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> ReleaseAsync(
        ReleaseReservationCommand request,
        CancellationToken ct)
    {
        var reservation = await reservationStore.FindAsync(
            request.Reference,
            ct)
            ?? throw new NotFoundException(nameof(Reservation), request.Reference);
        if (reservation.Status == ReservationStatus.Released) return true;
        if (reservation.Status != ReservationStatus.Active)
            throw new ConflictException($"A {reservation.Status} reservation cannot be released.");

        await reservationDesk.ReleaseAsync(
            reservation,
            request.Reason,
            ct);

        return true;
    }
}
