namespace NovaCore.Inventory.Domain.Reservations;

public sealed class ReservationLine : BaseEntity<Guid>
{
    /// <summary>Reservation it belongs to.</summary>
    public Guid ReservationId { get; private set; }
    /// <summary>Variant held.</summary>
    public Guid VariantId { get; private set; }
    /// <summary>Warehouse it is held in.</summary>
    public Guid WarehouseId { get; private set; }
    /// <summary>Quantity held.</summary>
    public int Quantity { get; private set; }

    private ReservationLine()
    {
    }

    /// <summary>
    /// Creates a line from what was taken.
    /// </summary>
    /// <param name="reservationId">Reservation id</param>
    /// <param name="allocation">Allocation</param>
    /// <returns>The line</returns>
    internal static ReservationLine Create(
        Guid reservationId,
        Allocation allocation)
        => new()
        {
            Id = Guid.CreateVersion7(),
            ReservationId = reservationId,
            VariantId = allocation.Level.VariantId,
            WarehouseId = allocation.Level.WarehouseId,
            Quantity = allocation.Quantity,
        };
}
