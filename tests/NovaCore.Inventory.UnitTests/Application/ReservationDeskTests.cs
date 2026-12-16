using Microsoft.Extensions.Options;

using NovaCore.Inventory.Application.Common;
using NovaCore.Inventory.Domain.Reservations;
using NovaCore.Inventory.Domain.Stock;
using NovaCore.Inventory.Domain.Warehouses;

namespace NovaCore.Inventory.UnitTests.Application;

public class ReservationDeskTests
{
    private const string Reference = "order-1";

    private readonly InMemoryStock _stock = new();
    private readonly Guid _variantId = Guid.CreateVersion7();

    [Fact]
    public async Task Holding_twice_sets_stock_aside_once()
    {
        var level = Stocked(10);
        var desk = Desk();

        await desk.HoldAsync(Reference, Wanted(3), default);
        var again = await desk.HoldAsync(
            Reference,
            Wanted(3),
            default);

        again.Success.ShouldBeTrue();
        level.Reserved.ShouldBe(3);
    }

    [Fact]
    public async Task A_shortage_is_remembered_and_can_be_tried_again()
    {
        var level = Stocked(2);
        var desk = Desk();

        var refused = await desk.HoldAsync(
            Reference,
            Wanted(3),
            default);
        _stock.Reservations[0].Status.ShouldBe(ReservationStatus.Failed);

        level.Add(
            MovementType.Receipt,
            1,
            new MovementContext(
                "receipt",
                DateTime.UtcNow,
                null));
        var accepted = await desk.HoldAsync(
            Reference,
            Wanted(3),
            default);

        refused.Shortages.ShouldHaveSingleItem().Available.ShouldBe(2);
        accepted.Success.ShouldBeTrue();
        level.Reserved.ShouldBe(3);
    }

    [Fact]
    public async Task Deducting_after_holding_sells_what_was_held()
    {
        var level = Stocked(5);
        var desk = Desk();

        await desk.HoldAsync(Reference, Wanted(2), default);
        await desk.DeductAsync(
            Reference,
            Wanted(2),
            null,
            default);
        await desk.DeductAsync(
            Reference,
            Wanted(2),
            null,
            default);

        level.OnHand.ShouldBe(3);
        level.Reserved.ShouldBe(0);
    }

    [Fact]
    public async Task Cancelling_a_sale_returns_it_once()
    {
        var level = Stocked(5);
        var desk = Desk();

        await desk.DeductAsync(
            Reference,
            Wanted(2),
            null,
            default);
        await desk.CancelAsync(
            Reference,
            "changed my mind",
            default);
        await desk.CancelAsync(
            Reference,
            "changed my mind",
            default);

        level.OnHand.ShouldBe(5);
        _stock.Reservations[0].Status.ShouldBe(ReservationStatus.Released);
    }

    [Fact]
    public async Task A_cancelled_reference_takes_no_stock_later()
    {
        var level = Stocked(5);
        var desk = Desk();

        await desk.CancelAsync(Reference, null, default);
        var late = await desk.HoldAsync(
            Reference,
            Wanted(1),
            default);

        late.Success.ShouldBeFalse();
        level.Reserved.ShouldBe(0);
    }

    [Fact]
    public async Task An_untracked_variant_holds_nothing()
    {
        Item(tracksStock: false);
        var desk = Desk();

        var result = await desk.DeductAsync(
            Reference,
            Wanted(100),
            null,
            default);

        result.Success.ShouldBeTrue();
        _stock.Movements.ShouldBeEmpty();
    }

    [Fact]
    public async Task An_unknown_variant_is_a_shortage()
    {
        var desk = Desk();

        var result = await desk.DeductAsync(
            Reference,
            Wanted(1),
            null,
            default);

        result.Success.ShouldBeFalse();
        _stock.Reservations.ShouldBeEmpty();
    }

    private IReadOnlyList<Demand> Wanted(
        int quantity) => [new(_variantId, quantity)];

    private StockLevel Stocked(int quantity)
    {
        Item(tracksStock: true);

        var warehouse = Warehouse.Create("MAIN", "Main");
        warehouse.MarkDefault(true);
        _stock.Add(warehouse);
        var level = StockLevel.Create(warehouse.Id, _variantId);
        level.Add(
            MovementType.Receipt,
            quantity,
            new MovementContext(
                "receipt",
                DateTime.UtcNow,
                null));
        _stock.Add(level);

        return level;
    }

    private void Item(bool tracksStock)
    {
        var item = StockItem.Create(_variantId);
        var snapshot = new ItemSnapshot(
            Guid.CreateVersion7(),
            "SKU",
            "Product",
            "Variant",
            tracksStock,
            true,
            [],
            DateTime.UtcNow);
        item.Apply(snapshot);
        _stock.Add(item);
    }

    private ReservationDesk Desk()
    {
        var options = Options.Create(new InventorySettings());

        return new ReservationDesk(
            _stock,
            _stock,
            _stock,
            new DefaultWarehouse(_stock, options),
            TimeProvider.System);
    }
}
