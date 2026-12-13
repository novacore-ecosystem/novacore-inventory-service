namespace NovaCore.Inventory.Application.Features.Catalog.Commands.RemoveProductStock;

public sealed record RemoveProductStockCommand(
    Guid ProductId,
    DateTime RemovedAt) : ICommand;
