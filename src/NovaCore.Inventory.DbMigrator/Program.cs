using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Migration;
using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;
using NovaCore.Inventory.DbMigrator.Hosting;
using NovaCore.Inventory.Infrastructure.Tenancy;
using NovaCore.Inventory.Persistence.Engine;

var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
var configuration = ConfigurationEngine.BuildConfiguration(environmentName);
var services = ConfigurationEngine.BuildServices(configuration);
services.AddMigration(
    new ConfigurationMigrationSettings(configuration),
    workflow => workflow.OnBefore = async (context, ct) =>
    {
        // The host and every tenant database carry the same tables
        var tenantRunner = context.Services.GetRequiredService<ITenantRunner>();
        var tenantIds = await tenantRunner.ListAsync(ct);
        foreach (var tenantId in tenantIds)
        {
            await tenantRunner.RunAsync(
                tenantId,
                async (scope, token) =>
                {
                    await scope
                        .GetRequiredService<InventoryDbContext>()
                        .Database
                        .MigrateAsync(token);
                    await EnsureDefaultWarehouseAsync(scope, token);
                },
                ct);
        }
    },
    typeof(Program).Assembly);

await using var provider = services.BuildServiceProvider();
var logger = provider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Inventory.DbMigrator starting (environment: {Environment})",
    environmentName);

if (!await provider.RunMigrationsAsync())
{
    logger.LogCritical("Inventory.DbMigrator failed");
    return 1;
}

logger.LogInformation("Inventory.DbMigrator completed");
return 0;

/// <summary>
/// Gives the database the warehouse everything falls back to
/// </summary>
/// <param name="scope">Services of the tenant</param>
static async Task EnsureDefaultWarehouseAsync(
    IServiceProvider scope,
    CancellationToken ct)
{
    var transaction = scope.GetRequiredService<IStockTransaction>();
    var defaultWarehouse = scope.GetRequiredService<DefaultWarehouse>();

    await transaction.RunAsync(
        async token => await defaultWarehouse.EnsureAsync(token),
        ct);
}
