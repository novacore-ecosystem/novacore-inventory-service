using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Inventory.Domain.Counts;
using NovaCore.Inventory.Domain.Stock;

namespace NovaCore.Inventory.UnitTests.Domain;

public class StockTests
{
    private static readonly MovementContext _context = new(
        "test",
        DateTime.UtcNow);

    [Fact]
    public void Reserved_stock_cannot_be_sold_twice()
    {
        var level = Level(Guid.NewGuid(), 3);
        level.Reserve(2, _context);

        level.Available.ShouldBe(1);
        Should.Throw<InvalidStateException>(() => level.Reserve(2, _context));
    }

    [Fact]
    public void The_default_warehouse_is_used_first_and_the_rest_comes_from_the_others()
    {
        var variantId = Guid.NewGuid();
        var main = Level(variantId, 2);
        var other = Level(variantId, 10);

        var plan = StockAllocator.Allocate(
            [new Demand(variantId, 5)],
            [other, main],
            main.WarehouseId);

        plan.IsComplete.ShouldBeTrue();
        plan.Allocations
            .Select(x => (x.Level, x.Quantity))
            .ShouldBe([(main, 2), (other, 3)]);
    }

    [Fact]
    public void A_bundle_needs_its_counted_parts_only()
    {
        var wax = Item(tracksStock: true);
        var haircut = Item(tracksStock: false);
        var combo = Item(
            tracksStock: false,
            new ComponentData(wax.Id, 2),
            new ComponentData(haircut.Id, 1));
        var items = new[] { wax, haircut, combo }.ToDictionary(x => x.Id);

        var (counted, unknown) = StockAllocator.Expand(
            [new Demand(combo.Id, 3)],
            items);
        var availability = Availability.Of(
            combo,
            items,
            new Dictionary<Guid, int>
            {
                [wax.Id] = 7,
            });

        unknown.ShouldBeEmpty();
        counted.ShouldBe([new Demand(wax.Id, 6)]);
        availability.ShouldBe(new Availability(true, 3));
    }

    [Fact]
    public void A_variant_that_is_not_counted_has_no_quantity()
    {
        var haircut = Item(tracksStock: false);
        var items = new Dictionary<Guid, StockItem>
        {
            [haircut.Id] = haircut,
        };

        var (counted, unknown) = StockAllocator.Expand(
            [new Demand(haircut.Id, 1)],
            items);

        counted.ShouldBeEmpty();
        unknown.ShouldBeEmpty();
        Availability.Of(
            haircut,
            items,
            new Dictionary<Guid, int>())
            .IsTracked
            .ShouldBeFalse();
    }

    [Fact]
    public void Older_news_about_a_variant_is_ignored()
    {
        var item = Item(tracksStock: true);

        var applied = item.Apply(Snapshot(false, DateTime.UtcNow.AddDays(-1)));

        applied.ShouldBeFalse();
        item.TracksStock.ShouldBeTrue();
    }

    [Fact]
    public void A_count_measures_against_the_quantity_at_its_start()
    {
        var variantId = Guid.NewGuid();
        var count = StockCount.Start(
            Guid.NewGuid(),
            note: null,
            new Dictionary<Guid, int>
            {
                [variantId] = 10,
            });

        count.Record(variantId, 8);

        count.Lines.Single().Difference.ShouldBe(-2);
    }

    private static StockLevel Level(
        Guid variantId,
        int quantity)
    {
        var level = StockLevel.Create(Guid.NewGuid(), variantId);
        level.Add(
            MovementType.Receipt,
            quantity,
            _context);

        return level;
    }

    private static StockItem Item(
        bool tracksStock,
        params ComponentData[] components)
    {
        var item = StockItem.Create(Guid.NewGuid());
        item.Apply(Snapshot(
            tracksStock,
            DateTime.UtcNow,
            components));

        return item;
    }

    private static ItemSnapshot Snapshot(
        bool tracksStock,
        DateTime changedAt,
        params ComponentData[] components)
        => new(
            Guid.NewGuid(),
            "SKU",
            "Product",
            "Default",
            tracksStock,
            IsActive: true,
            components,
            changedAt);
}
