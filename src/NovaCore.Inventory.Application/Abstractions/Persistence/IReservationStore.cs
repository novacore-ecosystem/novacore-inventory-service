namespace NovaCore.Inventory.Application.Abstractions.Persistence;

public interface IReservationStore
{
    /// <summary>
    /// Reads one with its lines, to show or change it.
    /// </summary>
    /// <param name="reference">Reference</param>
    /// <returns>The entity, or null</returns>
    Task<Reservation?> FindAsync(
        string reference,
        CancellationToken ct = default);

    /// <summary>
    /// Marks one to be saved.
    /// </summary>
    /// <param name="reservation">Reservation</param>
    void Add(Reservation reservation);
}
