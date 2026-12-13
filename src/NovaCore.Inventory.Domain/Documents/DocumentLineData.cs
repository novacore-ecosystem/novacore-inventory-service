namespace NovaCore.Inventory.Domain.Documents;

public sealed record DocumentLineData(
    Guid VariantId,
    int Quantity,
    decimal? UnitCost = null);
