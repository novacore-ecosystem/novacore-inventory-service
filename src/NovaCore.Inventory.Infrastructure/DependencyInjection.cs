using NovaCore.BuildingBlock.Infrastructure.Extensions;
using NovaCore.Inventory.Application.Common;
using NovaCore.Inventory.Infrastructure.Messaging;

namespace NovaCore.Inventory.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers settings and events
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<InventorySettings>(
            configuration.GetSection(InventorySettings.Section));
        services
            .AddAppLogger()
            .AddMessaging(configuration);

        return services;
    }
}
