namespace NovaCore.Inventory.Domain.Counts;

/// <summary>
/// Checking what is really in a warehouse.
/// </summary>
/// <remarks>
/// Differences are measured against the quantity at the start, so sales made while counting stay.
/// </remarks>
public sealed class StockCount : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest number.</summary>
    public const int MaxNumberLength = 50;
    /// <summary>Longest note.</summary>
    public const int MaxNoteLength = 500;

    /// <summary>Unique number.</summary>
    public string Number { get; private set; } = string.Empty;
    /// <summary>Warehouse being counted.</summary>
    public Guid WarehouseId { get; private set; }
    /// <summary>Where it is in its life.</summary>
    public CountStatus Status { get; private set; }
    /// <summary>Free text.</summary>
    public string Note { get; private set; } = string.Empty;
    /// <summary>When the differences were applied.</summary>
    public DateTime? CompletedAt { get; private set; }
    /// <summary>What is counted.</summary>
    public ICollection<StockCountLine> Lines { get; private set; } = [];

    private StockCount()
    {
    }

    #region Lifecycle

    // Opened with the quantities on record, filled in, then completed or cancelled.

    /// <summary>
    /// Opens a count.
    /// </summary>
    /// <param name="warehouseId">Warehouse</param>
    /// <param name="note">Note</param>
    /// <param name="expected">Quantity on record by variant id</param>
    /// <returns>The count</returns>
    public static StockCount Start(
        Guid warehouseId,
        string? note,
        IReadOnlyDictionary<Guid, int> expected)
    {
        if (expected.Count == 0)
            throw ExceptionFactory.RequiredField("There is nothing to count.");

        var count = new StockCount
        {
            Id = Guid.CreateVersion7(),
            WarehouseId = warehouseId,
            Status = CountStatus.Open,
            Note = Guard.Optional(
                note,
                MaxNoteLength,
                "Note"),
        };
        count.Number = DocumentNumber.Next("CC", count.Id);
        foreach (var (variantId, quantity) in expected)
            count.Lines.Add(StockCountLine.Create(
                count.Id,
                variantId,
                quantity));

        return count;
    }

    /// <summary>
    /// Writes down what was found for a variant.
    /// </summary>
    /// <param name="variantId">Variant id</param>
    /// <param name="counted">Quantity found</param>
    public void Record(
        Guid variantId,
        int counted)
    {
        EnsureOpen();
        var line = Lines.FirstOrDefault(x => x.VariantId == variantId)
            ?? throw ExceptionFactory.EntityNotFound("The variant is not part of this count.");
        line.Record(counted);
    }

    /// <summary>
    /// Closes the count so its differences can be applied.
    /// </summary>
    /// <param name="at">When</param>
    public void Complete(DateTime at)
    {
        EnsureOpen();
        if (Lines.All(x => x.Counted is null))
            throw ExceptionFactory.InvalidState("Nothing has been counted yet.");

        Status = CountStatus.Completed;
        CompletedAt = at;
    }

    /// <summary>
    /// Gives the count up.
    /// </summary>
    public void Cancel()
    {
        EnsureOpen();
        Status = CountStatus.Cancelled;
    }

    #endregion

    /// <summary>
    /// Stops changes to a closed count.
    /// </summary>
    private void EnsureOpen()
    {
        if (Status != CountStatus.Open)
            throw ExceptionFactory.InvalidStatus($"The count is already {Status}.");
    }
}
