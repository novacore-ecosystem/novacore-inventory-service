using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Reservations.Commands.HoldStock;

public sealed class HoldStockHandler(
    IStockTransaction stockTransaction,
    ReservationDesk reservationDesk) : ICommandHandler<HoldStockCommand, HoldResult>
{
    public async Task<HoldResult> Handle(
        HoldStockCommand request,
        CancellationToken ct = default)
    {
        var result = await stockTransaction.RunAsync(
            async token => await reservationDesk.HoldAsync(
                request.Reference,
                request.Items,
                token),
            ct);

        return result;
    }
}
