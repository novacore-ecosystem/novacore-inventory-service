namespace NovaCore.Inventory.Domain.Stock;

/// <summary>
/// Quantity of one variant in one warehouse.
/// </summary>
public sealed class StockLevel : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Warehouse.</summary>
    public Guid WarehouseId { get; private set; }
    /// <summary>Variant.</summary>
    public Guid VariantId { get; private set; }
    /// <summary>Quantity physically there.</summary>
    public int OnHand { get; private set; }
    /// <summary>Quantity set aside for buyers.</summary>
    public int Reserved { get; private set; }
    /// <summary>Quantity at which to restock; zero for never.</summary>
    public int ReorderPoint { get; private set; }
    /// <summary>Quantity that can still be sold.</summary>
    public int Available => Math.Max(OnHand - Reserved, 0);
    /// <summary>Whether it is time to restock.</summary>
    public bool IsLow => ReorderPoint > 0 && Available <= ReorderPoint;

    private StockLevel()
    {
    }

    /// <summary>
    /// Creates an empty level.
    /// </summary>
    /// <param name="warehouseId">Warehouse id</param>
    /// <param name="variantId">Variant id</param>
    /// <returns>The level</returns>
    public static StockLevel Create(
        Guid warehouseId,
        Guid variantId)
        => new()
        {
            Id = Guid.CreateVersion7(),
            WarehouseId = warehouseId,
            VariantId = variantId,
        };

    /// <summary>
    /// Sets when to restock.
    /// </summary>
    /// <param name="reorderPoint">Reorder point</param>
    public void SetReorderPoint(int reorderPoint)
    {
        if (reorderPoint < 0)
            throw ExceptionFactory.InvalidRange("The reorder point cannot be negative.");

        ReorderPoint = reorderPoint;
    }

    #region Movements

    // Every change of a quantity returns the ledger entry that describes it.

    /// <summary>
    /// Takes goods in.
    /// </summary>
    /// <param name="type">Receipt, transfer in or return</param>
    /// <param name="quantity">Quantity</param>
    /// <param name="context">What caused it</param>
    /// <returns>The entry</returns>
    public StockMovement Add(
        MovementType type,
        int quantity,
        MovementContext context)
    {
        EnsurePositive(quantity);
        OnHand += quantity;

        return StockMovement.Record(
            this,
            type,
            quantity,
            context);
    }

    /// <summary>
    /// Sends goods out that nobody set aside.
    /// </summary>
    /// <param name="type">Issue, sale or transfer out</param>
    /// <param name="quantity">Quantity</param>
    /// <param name="context">What caused it</param>
    /// <returns>The entry</returns>
    public StockMovement Remove(
        MovementType type,
        int quantity,
        MovementContext context)
    {
        EnsurePositive(quantity);
        EnsureAvailable(quantity);
        OnHand -= quantity;

        return StockMovement.Record(
            this,
            type,
            -quantity,
            context);
    }

    /// <summary>
    /// Corrects the quantity to match reality.
    /// </summary>
    /// <param name="type">Adjustment or count</param>
    /// <param name="change">Signed change</param>
    /// <param name="context">What caused it</param>
    /// <returns>The entry</returns>
    public StockMovement Correct(
        MovementType type,
        int change,
        MovementContext context)
    {
        if (OnHand + change < 0)
            throw ExceptionFactory.InvalidState("Stock cannot go below zero.");

        OnHand += change;

        return StockMovement.Record(
            this,
            type,
            change,
            context);
    }

    /// <summary>
    /// Sets goods aside.
    /// </summary>
    /// <param name="quantity">Quantity</param>
    /// <param name="context">What caused it</param>
    /// <returns>The entry</returns>
    public StockMovement Reserve(
        int quantity,
        MovementContext context)
    {
        EnsurePositive(quantity);
        EnsureAvailable(quantity);
        Reserved += quantity;

        return StockMovement.Record(
            this,
            MovementType.Reservation,
            quantity,
            context);
    }

    /// <summary>
    /// Puts goods that were set aside back on sale.
    /// </summary>
    /// <param name="quantity">Quantity</param>
    /// <param name="context">What caused it</param>
    /// <returns>The entry</returns>
    public StockMovement Release(
        int quantity,
        MovementContext context)
    {
        EnsurePositive(quantity);
        EnsureReserved(quantity);
        Reserved -= quantity;

        return StockMovement.Record(
            this,
            MovementType.Release,
            -quantity,
            context);
    }

    /// <summary>
    /// Sends out goods that were set aside.
    /// </summary>
    /// <param name="quantity">Quantity</param>
    /// <param name="context">What caused it</param>
    /// <returns>The entry</returns>
    public StockMovement Sell(
        int quantity,
        MovementContext context)
    {
        EnsurePositive(quantity);
        EnsureReserved(quantity);
        Reserved -= quantity;
        OnHand = Math.Max(OnHand - quantity, 0);

        return StockMovement.Record(
            this,
            MovementType.Sale,
            -quantity,
            context);
    }

    #endregion

    /// <summary>
    /// Refuses a quantity below one.
    /// </summary>
    /// <param name="quantity">Quantity</param>
    private static void EnsurePositive(int quantity)
    {
        if (quantity <= 0)
            throw ExceptionFactory.InvalidRange("Quantities must be at least one.");
    }

    /// <summary>
    /// Refuses taking more than is free.
    /// </summary>
    /// <param name="quantity">Quantity</param>
    private void EnsureAvailable(int quantity)
    {
        if (quantity > Available)
            throw ExceptionFactory.InvalidState($"Only {Available} available.");
    }

    /// <summary>
    /// Refuses taking more than is set aside.
    /// </summary>
    /// <param name="quantity">Quantity</param>
    private void EnsureReserved(int quantity)
    {
        if (quantity > Reserved)
            throw ExceptionFactory.InvalidState($"Only {Reserved} set aside.");
    }
}
