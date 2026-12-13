using Microsoft.EntityFrameworkCore;

using NovaCore.Inventory.Persistence.Engine;

namespace NovaCore.Inventory.UnitTests.Persistence;

public class ModelTests
{
    [Fact]
    public void The_model_matches_the_migrations()
    {
        using var context = new InventoryDbContextFactory().CreateDbContext([]);

        context.Database.HasPendingModelChanges().ShouldBeFalse();
    }
}
