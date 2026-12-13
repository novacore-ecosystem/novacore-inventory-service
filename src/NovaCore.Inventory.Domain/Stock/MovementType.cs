namespace NovaCore.Inventory.Domain.Stock;

public enum MovementType
{
    /// <summary>Goods came in.</summary>
    Receipt = 1,
    /// <summary>Goods went out by hand.</summary>
    Issue,
    /// <summary>Sent to another warehouse.</summary>
    TransferOut,
    /// <summary>Came from another warehouse.</summary>
    TransferIn,
    /// <summary>Correction.</summary>
    Adjustment,
    /// <summary>Correction found by counting.</summary>
    Count,
    /// <summary>Set aside for a buyer.</summary>
    Reservation,
    /// <summary>No longer set aside.</summary>
    Release,
    /// <summary>Sold.</summary>
    Sale,
    /// <summary>A sale undone.</summary>
    Return,
}
