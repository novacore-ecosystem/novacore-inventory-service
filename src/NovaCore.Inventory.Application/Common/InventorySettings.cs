namespace NovaCore.Inventory.Application.Common;

public sealed class InventorySettings
{
    /// <summary>Configuration section.</summary>
    public const string Section = "Inventory";
    /// <summary>Code of the warehouse created when there is none.</summary>
    public string DefaultWarehouseCode { get; set; } = "MAIN";
    /// <summary>Name of that warehouse.</summary>
    public string DefaultWarehouseName { get; set; } = "Main warehouse";
}
