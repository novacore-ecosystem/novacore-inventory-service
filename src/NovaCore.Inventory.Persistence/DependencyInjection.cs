using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.BuildingBlock.Application.Extensions;
using NovaCore.BuildingBlock.MultiTenancy.Ef;
using NovaCore.BuildingBlock.MultiTenancy.Ef.Configuration;
using NovaCore.BuildingBlock.Persistence.Audit;
using NovaCore.Inventory.Persistence.Engine;
using NovaCore.Inventory.Persistence.Engine.UnitOfWork;

using Npgsql;

using OpenTelemetry.Trace;

namespace NovaCore.Inventory.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database access; the multi-tenancy services must be registered first
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDatabaseContext(configuration)
            .AddPersistenceServices()
            .AddUnitOfWork()
            .AddAuditHierarchy();

        return services;
    }

    /// <summary>
    /// Traces database calls
    /// </summary>
    /// <param name="builder">Tracer builder</param>
    /// <returns>The same builder</returns>
    public static TracerProviderBuilder AddPersistenceTracing(
        this TracerProviderBuilder builder)
    {
        return builder.AddNpgsql();
    }

    /// <summary>
    /// Registers the context that follows the current tenant
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        var options = new TenantDbOptions
        {
            HostConnectionString = connectionString,
        };

        services.AddTenantDbContext<InventoryDbContext>(options);

        return services;
    }

    /// <summary>

    /// <summary>
    /// Registers read and write services
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddPersistenceServices(
        this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScopedByInterface(
            typeof(IPersistenceService),
            typeof(InventoryDbContext));

        return services;
    }

    /// <summary>
    /// Registers the unit of work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUnitOfWork(
        this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, InventoryUnitOfWork>();

        return services;
    }

    /// <summary>
    /// Declares how audit entries group their entities
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddAuditHierarchy(
        this IServiceCollection services)
    {
        services.ConfigureAuditHierarchy(builder =>
        {
            builder.Entity<Warehouse>().IsRoot(x => x.Id);
            builder.Entity<StockItem>().IsRoot(x => x.Id);
            builder
                .Entity<StockItemComponent>()
                .BelongsTo<StockItem>(x => x.ItemId);
            builder.Entity<StockLevel>().IsRoot(x => x.Id);
            builder.Entity<Reservation>().IsRoot(x => x.Id);
            builder
                .Entity<ReservationLine>()
                .BelongsTo<Reservation>(x => x.ReservationId);
            builder.Entity<StockDocument>().IsRoot(x => x.Id);
            builder
                .Entity<StockDocumentLine>()
                .BelongsTo<StockDocument>(x => x.DocumentId);
            builder.Entity<StockCount>().IsRoot(x => x.Id);
            builder
                .Entity<StockCountLine>()
                .BelongsTo<StockCount>(x => x.CountId);
        });

        return services;
    }
}
