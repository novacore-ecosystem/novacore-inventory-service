namespace NovaCore.Inventory.Application.Features.Catalog.Commands.RemoveStockItem;

public sealed record RemoveStockItemCommand(
    Guid ProductId,
    Guid VariantId,
    DateTime RemovedAt) : ICommand;
