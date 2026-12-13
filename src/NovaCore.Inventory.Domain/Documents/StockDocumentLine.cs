namespace NovaCore.Inventory.Domain.Documents;

public sealed class StockDocumentLine : BaseEntity<Guid>
{
    /// <summary>Document it belongs to.</summary>
    public Guid DocumentId { get; private set; }
    /// <summary>Variant concerned.</summary>
    public Guid VariantId { get; private set; }
    /// <summary>Quantity; signed only on adjustments.</summary>
    public int Quantity { get; private set; }
    /// <summary>Cost of one unit.</summary>
    public decimal? UnitCost { get; private set; }

    private StockDocumentLine()
    {
    }

    /// <summary>
    /// Creates a line.
    /// </summary>
    /// <param name="documentId">Document id</param>
    /// <param name="data">Data</param>
    /// <returns>The line</returns>
    internal static StockDocumentLine Create(
        Guid documentId,
        DocumentLineData data)
        => new()
        {
            Id = Guid.CreateVersion7(),
            DocumentId = documentId,
            VariantId = data.VariantId,
            Quantity = data.Quantity,
            UnitCost = data.UnitCost,
        };
}
