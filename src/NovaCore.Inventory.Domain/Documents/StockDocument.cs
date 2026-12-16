namespace NovaCore.Inventory.Domain.Documents;

/// <summary>
/// Paper trail of a manual stock change; stock moves when it is confirmed
/// </summary>
public sealed class StockDocument : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest number</summary>
    public const int MaxNumberLength = 50;
    /// <summary>Longest note</summary>
    public const int MaxNoteLength = 500;

    /// <summary>Unique number</summary>
    public string Number { get; private set; } = string.Empty;
    /// <summary>What it does</summary>
    public DocumentType Type { get; private set; }
    /// <summary>Where it is in its life</summary>
    public DocumentStatus Status { get; private set; }
    /// <summary>Warehouse concerned, the source of a transfer</summary>
    public Guid WarehouseId { get; private set; }
    /// <summary>Destination of a transfer</summary>
    public Guid? TargetWarehouseId { get; private set; }
    /// <summary>Free text</summary>
    public string Note { get; private set; } = string.Empty;
    /// <summary>When it was applied</summary>
    public DateTime? ConfirmedAt { get; private set; }
    /// <summary>What it moves</summary>
    public ICollection<StockDocumentLine> Lines { get; private set; } = [];

    private StockDocument()
    {
    }

    #region Lifecycle

    // Drafted, then confirmed or cancelled once

    /// <summary>
    /// Creates a draft
    /// </summary>
    /// <param name="type">Type</param>
    /// <param name="warehouseId">Warehouse</param>
    /// <param name="targetWarehouseId">Destination of a transfer</param>
    /// <param name="note">Note</param>
    /// <param name="lines">Lines</param>
    /// <returns>The document</returns>
    public static StockDocument Create(
        DocumentType type,
        Guid warehouseId,
        Guid? targetWarehouseId,
        string? note,
        IReadOnlyList<DocumentLineData> lines)
    {
        EnsureRoute(
            type,
            warehouseId,
            targetWarehouseId);
        EnsureLines(type, lines);

        var document = new StockDocument
        {
            Id = Guid.CreateVersion7(),
            Type = type,
            Status = DocumentStatus.Draft,
            WarehouseId = warehouseId,
            TargetWarehouseId = targetWarehouseId,
            Note = Guard.Optional(
                note,
                MaxNoteLength,
                "Note"),
        };
        document.Number = DocumentNumber.Next(ToPrefix(type), document.Id);
        foreach (var line in lines)
            document.Lines.Add(StockDocumentLine.Create(document.Id, line));

        return document;
    }

    /// <summary>
    /// Marks the document as applied
    /// </summary>
    /// <param name="at">When</param>
    public void Confirm(DateTime at)
    {
        EnsureDraft();
        Status = DocumentStatus.Confirmed;
        ConfirmedAt = at;
    }

    /// <summary>
    /// Gives the draft up
    /// </summary>
    public void Cancel()
    {
        EnsureDraft();
        Status = DocumentStatus.Cancelled;
    }

    #endregion

    /// <summary>
    /// Stops a second decision on a document
    /// </summary>
    private void EnsureDraft()
    {
        if (Status != DocumentStatus.Draft)
            throw ExceptionFactory.InvalidStatus($"The document is already {Status}.");
    }

    /// <summary>
    /// Stops a destination that does not suit the type
    /// </summary>
    /// <param name="type">Type</param>
    /// <param name="warehouseId">Warehouse</param>
    /// <param name="targetWarehouseId">Destination</param>
    private static void EnsureRoute(
        DocumentType type,
        Guid warehouseId,
        Guid? targetWarehouseId)
    {
        if (type != DocumentType.Transfer)
        {
            if (targetWarehouseId is not null)
                throw ExceptionFactory.InvalidState("Only a transfer has a destination.");

            return;
        }

        if (targetWarehouseId is null || targetWarehouseId == warehouseId)
            throw ExceptionFactory.InvalidState("A transfer needs another warehouse as destination.");
    }

    /// <summary>
    /// Stops empty, repeated and wrongly signed lines
    /// </summary>
    /// <param name="type">Type</param>
    /// <param name="lines">Lines</param>
    private static void EnsureLines(
        DocumentType type,
        IReadOnlyList<DocumentLineData> lines)
    {
        if (lines.Count == 0)
            throw ExceptionFactory.RequiredField("A document needs at least one line.");
        if (lines.DistinctBy(x => x.VariantId).Count() != lines.Count)
            throw ExceptionFactory.Duplicate("A variant is listed twice.");
        var hasInvalidQuantity = lines.Any(x => x.Quantity == 0
            || (type != DocumentType.Adjustment && x.Quantity < 0));
        if (hasInvalidQuantity)
            throw ExceptionFactory.InvalidRange("Quantities must be at least one; only adjustments may be negative.");
    }

    /// <summary>
    /// Start of the number of a document
    /// </summary>
    /// <param name="type">Type</param>
    /// <returns>The prefix</returns>
    private static string ToPrefix(DocumentType type)
        => type switch
        {
            DocumentType.Receipt => "RC",
            DocumentType.Issue => "IS",
            DocumentType.Transfer => "TR",
            _ => "AD",
        };
}
