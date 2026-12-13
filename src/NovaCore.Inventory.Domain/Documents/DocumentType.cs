namespace NovaCore.Inventory.Domain.Documents;

public enum DocumentType
{
    /// <summary>Goods come in.</summary>
    Receipt = 1,
    /// <summary>Goods go out.</summary>
    Issue,
    /// <summary>Goods move between warehouses.</summary>
    Transfer,
    /// <summary>Quantities are corrected.</summary>
    Adjustment,
}
