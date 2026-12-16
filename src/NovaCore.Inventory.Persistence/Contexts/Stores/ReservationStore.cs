using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Persistence.Engine;

namespace NovaCore.Inventory.Persistence.Contexts.Stores;

public sealed class ReservationStore(
    InventoryDbContext context) : IReservationStore, IPersistenceService
{
    public async Task<Reservation?> FindAsync(
        string reference,
        CancellationToken ct = default)
    {
        return await context.Reservations
            .FirstOrDefaultAsync(x => x.Reference == reference, ct);
    }

    public void Add(Reservation reservation)
    {
        context.Reservations.Add(reservation);
    }
}
