namespace NovaCore.Inventory.Domain.Counts;

public enum CountStatus
{
    /// <summary>Quantities are being counted.</summary>
    Open = 1,
    /// <summary>Differences were applied.</summary>
    Completed,
    /// <summary>Given up.</summary>
    Cancelled,
}
