namespace NovaCore.Inventory.Domain.Documents;

public enum DocumentStatus
{
    /// <summary>Can still change; stock is untouched.</summary>
    Draft = 1,
    /// <summary>Applied to stock.</summary>
    Confirmed,
    /// <summary>Given up.</summary>
    Cancelled,
}
