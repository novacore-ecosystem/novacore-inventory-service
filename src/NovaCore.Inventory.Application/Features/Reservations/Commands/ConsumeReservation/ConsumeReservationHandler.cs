using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Reservations.Commands.ConsumeReservation;

public sealed class ConsumeReservationHandler(
    IStockTransaction stockTransaction,
    IReservationStore reservationStore,
    ReservationDesk reservationDesk) : ICommandHandler<ConsumeReservationCommand>
{
    public async Task Handle(
        ConsumeReservationCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await ConsumeAsync(request, token),
            ct);
    }

    /// <summary>
    /// Sells what is set aside; consuming again changes nothing
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> ConsumeAsync(
        ConsumeReservationCommand request,
        CancellationToken ct)
    {
        var reservation = await reservationStore.FindAsync(
            request.Reference,
            ct)
            ?? throw new NotFoundException(nameof(Reservation), request.Reference);
        if (reservation.Status == ReservationStatus.Consumed) return true;
        if (reservation.Status != ReservationStatus.Active)
            throw new ConflictException($"A {reservation.Status} reservation cannot be consumed.");

        await reservationDesk.SellAsync(reservation, ct);

        return true;
    }
}
