using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Reservations.Commands.CancelReservation;

public sealed class CancelReservationHandler(
    IStockTransaction stockTransaction,
    ReservationDesk reservationDesk) : ICommandHandler<CancelReservationCommand>
{
    public async Task Handle(
        CancelReservationCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token =>
            {
                await reservationDesk.CancelAsync(
                    request.Reference,
                    request.Reason,
                    token);
                return true;
            },
            ct);
    }
}
