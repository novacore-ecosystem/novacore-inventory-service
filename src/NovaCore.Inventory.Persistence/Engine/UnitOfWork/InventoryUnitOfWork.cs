using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;

namespace NovaCore.Inventory.Persistence.Engine.UnitOfWork;

public sealed class InventoryUnitOfWork(InventoryDbContext context)
    : PostgreSqlUnitOfWork<InventoryDbContext>(context), IUnitOfWork
{
}
