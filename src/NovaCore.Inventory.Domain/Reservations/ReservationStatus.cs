namespace NovaCore.Inventory.Domain.Reservations;

public enum ReservationStatus
{
    /// <summary>Stock is set aside.</summary>
    Active = 1,
    /// <summary>The stock left.</summary>
    Consumed,
    /// <summary>Nothing is held or sold.</summary>
    Released,
    /// <summary>There was not enough stock.</summary>
    Failed,
}
