using Microsoft.EntityFrameworkCore.Design;

namespace NovaCore.Inventory.Persistence.Engine;

/// <summary>
/// Builds the context for EF design-time tools.
/// </summary>
public sealed class InventoryDbContextFactory : IDesignTimeDbContextFactory<InventoryDbContext>
{
    /// <summary>
    /// Creates a context without the application host.
    /// </summary>
    /// <param name="args">Tool arguments</param>
    /// <returns>The context</returns>
    public InventoryDbContext CreateDbContext(string[] args)
    {
        // Scaffolding never connects, so a placeholder is enough when the variable is unset
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Database=inventory";

        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new InventoryDbContext(options);
    }
}
