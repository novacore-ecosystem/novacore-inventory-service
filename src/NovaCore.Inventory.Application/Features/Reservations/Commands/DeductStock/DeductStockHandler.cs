using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Reservations.Commands.DeductStock;

public sealed class DeductStockHandler(
    IStockTransaction stockTransaction,
    ReservationDesk reservationDesk) : ICommandHandler<DeductStockCommand, HoldResult>
{
    public async Task<HoldResult> Handle(
        DeductStockCommand request,
        CancellationToken ct = default)
    {
        var result = await stockTransaction.RunAsync(
            async token => await reservationDesk.DeductAsync(
                request.Reference,
                request.Items,
                request.Note,
                token),
            ct);

        return result;
    }
}
