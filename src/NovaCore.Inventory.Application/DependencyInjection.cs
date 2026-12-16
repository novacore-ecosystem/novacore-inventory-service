using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.BuildingBlock.Application;
using NovaCore.Inventory.Application.Common;
using NovaCore.Inventory.Application.Features.Documents.Common;

namespace NovaCore.Inventory.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddApplicationBehaviors();
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<DefaultWarehouse>();
        services.AddScoped<ReservationDesk>();
        services.AddScoped<AvailabilityReader>();
        services.AddScoped<DocumentPoster>();

        return services;
    }
}
