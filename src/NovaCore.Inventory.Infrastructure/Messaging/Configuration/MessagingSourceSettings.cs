namespace NovaCore.Inventory.Infrastructure.Messaging.Configuration;

public sealed class MessagingSourceSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Messaging:Sources";
    /// <summary>Topic prefix of the tenant service.</summary>
    public string Tenancy { get; set; } = "tenancy-service";
    /// <summary>Topic prefix of the product service.</summary>
    public string Product { get; set; } = "product-service";
    /// <summary>Topic prefix of the order service.</summary>
    public string Orders { get; set; } = "order-service";
}
