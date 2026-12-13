namespace NovaCore.Inventory.Application.Features.Catalog.Commands.UpsertStockItem;

public sealed record UpsertStockItemCommand(
    Guid VariantId,
    ItemSnapshot Snapshot) : ICommand;
