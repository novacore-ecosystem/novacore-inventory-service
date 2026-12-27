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
        /// <summary>Create</summary>
        public const string Create = "inventory-service:warehouses:create";
        /// <summary>Change</summary>
        public const string Update = "inventory-service:warehouses:update";
    }

    public static class Stock
    {
        /// <summary>Read quantities and the ledger</summary>
        public const string View = "inventory-service:stocks:view";
        /// <summary>Create</summary>
        public const string Create = "inventory-service:stocks:create";
        /// <summary>Change</summary>
        public const string Update = "inventory-service:stocks:update";
        /// <summary>Confirm so the change takes effect</summary>
        public const string Confirm = "inventory-service:stocks:confirm";
        /// <summary>Cancel</summary>
        public const string Cancel = "inventory-service:stocks:cancel";
    }

    public static class Reservation
    {
        /// <summary>Read reservations</summary>
        public const string View = "inventory-service:reservations:view";
        /// <summary>Create</summary>
        public const string Create = "inventory-service:reservations:create";
        /// <summary>Consume</summary>
        public const string Consume = "inventory-service:reservations:consume";
        /// <summary>Release</summary>
        public const string Release = "inventory-service:reservations:release";
    }

    public static class DeadLetter
    {
        /// <summary>Read events that kept failing</summary>
        public const string View = "inventory-service:dead-letters:view";
        /// <summary>Run failed events again</summary>
        public const string Retry = "inventory-service:dead-letters:retry";
    }
}
