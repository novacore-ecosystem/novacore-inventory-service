namespace NovaCore.Inventory.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
public static class InventoryPermissions
{
    public static class Warehouse
    {
        /// <summary>Read warehouses</summary>
        public const string View = "inventory-service:warehouses:view";
        /// <summary>Change warehouses</summary>
        public const string Manage = "inventory-service:warehouses:manage";
    }

    public static class Stock
    {
        /// <summary>Read quantities and the ledger</summary>
        public const string View = "inventory-service:stocks:view";
        /// <summary>Receive, issue, transfer, adjust and count stock</summary>
        public const string Manage = "inventory-service:stocks:manage";
    }

    public static class Reservation
    {
        /// <summary>Read reservations</summary>
        public const string View = "inventory-service:reservations:view";
        /// <summary>Hold, release and consume stock</summary>
        public const string Manage = "inventory-service:reservations:manage";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "inventory-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Manage = "inventory-service:dead-letters:manage";
    }
}
