namespace NovaCore.Inventory.Domain.Counts;

public sealed class StockCountLine : BaseEntity<Guid>
{
    /// <summary>Count it belongs to</summary>
    public Guid CountId { get; private set; }
    /// <summary>Variant counted</summary>
    public Guid VariantId { get; private set; }
    /// <summary>Quantity on record when counting began</summary>
    public int Expected { get; private set; }
    /// <summary>Quantity found</summary>
    public int? Counted { get; private set; }
    /// <summary>Found minus expected, zero until counted</summary>
    public int Difference => Counted is null
        ? 0
        : Counted.Value - Expected;

    private StockCountLine()
    {
    }

    /// <summary>
    /// Creates a line to count
    /// </summary>
    /// <param name="countId">Count id</param>
    /// <param name="variantId">Variant id</param>
    /// <param name="expected">Quantity on record</param>
    /// <returns>The line</returns>
    internal static StockCountLine Create(
        Guid countId,
        Guid variantId,
        int expected)
        => new()
        {
            Id = Guid.CreateVersion7(),
            CountId = countId,
            VariantId = variantId,
            Expected = expected,
        };

    /// <summary>
    /// Writes down what was found
    /// </summary>
    /// <param name="counted">Quantity found</param>
    internal void Record(int counted)
    {
        if (counted < 0)
            throw ExceptionFactory.InvalidRange("A counted quantity cannot be negative.");

        Counted = counted;
    }
}
