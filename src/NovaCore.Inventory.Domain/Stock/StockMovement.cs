namespace NovaCore.Inventory.Domain.Stock;

/// <summary>
/// One line of the stock ledger; never changed after it is written.
/// </summary>
public sealed class StockMovement : BaseEntity<Guid>
{
    /// <summary>Longest reference.</summary>
    public const int MaxReferenceLength = 100;
    /// <summary>Longest note.</summary>
    public const int MaxNoteLength = 500;

    /// <summary>Variant that moved.</summary>
    public Guid VariantId { get; private set; }
    /// <summary>Warehouse it moved in.</summary>
    public Guid WarehouseId { get; private set; }
    /// <summary>Why it moved.</summary>
    public MovementType Type { get; private set; }
    /// <summary>Signed change of the quantity concerned.</summary>
    public int Quantity { get; private set; }
    /// <summary>Quantity in the warehouse afterwards.</summary>
    public int OnHandAfter { get; private set; }
    /// <summary>Quantity set aside afterwards.</summary>
    public int ReservedAfter { get; private set; }
    /// <summary>Document, order or count that caused it.</summary>
    public string Reference { get; private set; } = string.Empty;
    /// <summary>Free text.</summary>
    public string Note { get; private set; } = string.Empty;
    /// <summary>When it happened.</summary>
    public DateTime OccurredAt { get; private set; }

    private StockMovement()
    {
    }

    /// <summary>
    /// Writes down a change of a level.
    /// </summary>
    /// <param name="level">Level after the change</param>
    /// <param name="type">Type</param>
    /// <param name="quantity">Signed quantity</param>
    /// <param name="context">What caused it</param>
    /// <returns>The entry</returns>
    internal static StockMovement Record(
        StockLevel level,
        MovementType type,
        int quantity,
        MovementContext context)
        => new()
        {
            Id = Guid.CreateVersion7(),
            VariantId = level.VariantId,
            WarehouseId = level.WarehouseId,
            Type = type,
            Quantity = quantity,
            OnHandAfter = level.OnHand,
            ReservedAfter = level.Reserved,
            Reference = Guard.Required(
                context.Reference,
                MaxReferenceLength,
                "Reference"),
            Note = Guard.Optional(
                context.Note,
                MaxNoteLength,
                "Note"),
            OccurredAt = context.OccurredAt,
        };
}
