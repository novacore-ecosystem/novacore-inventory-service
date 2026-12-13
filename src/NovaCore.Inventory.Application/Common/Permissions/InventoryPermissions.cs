namespace NovaCore.Inventory.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service.
/// </summary>
public static class InventoryPermissions
{
    public static class Warehouse
    {
        /// <summary>Read warehouses.</summary>
        public const string View = "inventory-warehouse:view";
        /// <summary>Change warehouses.</summary>
        public const string Manage = "inventory-warehouse:manage";
    }

    public static class Stock
    {
        /// <summary>Read quantities and the ledger.</summary>
        public const string View = "inventory-stock:view";
        /// <summary>Receive, issue, transfer, adjust and count stock.</summary>
        public const string Manage = "inventory-stock:manage";
    }

    public static class Reservation
    {
        /// <summary>Read reservations.</summary>
        public const string View = "inventory-reservation:view";
        /// <summary>Hold, release and consume stock.</summary>
        public const string Manage = "inventory-reservation:manage";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing.</summary>
        public const string View = "inventory-dead-letter:view";
        /// <summary>Run failed events again.</summary>
        public const string Manage = "inventory-dead-letter:manage";
    }
}
