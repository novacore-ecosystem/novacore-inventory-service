using NovaCore.BuildingBlock.Persistence.Ef.DbContext;

namespace NovaCore.Inventory.Persistence.Engine;

public sealed class InventoryDbContext(
    DbContextOptions<InventoryDbContext> options)
    : DbContextBase(options)
{
    public DbSet<Warehouse> Warehouses { get; set; } = null!;
    public DbSet<StockItem> StockItems { get; set; } = null!;
    public DbSet<StockLevel> StockLevels { get; set; } = null!;
    public DbSet<StockMovement> StockMovements { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;
    public DbSet<StockDocument> Documents { get; set; } = null!;
    public DbSet<StockCount> Counts { get; set; } = null!;
}
