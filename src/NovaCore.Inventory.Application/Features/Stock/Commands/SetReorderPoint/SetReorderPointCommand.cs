namespace NovaCore.Inventory.Application.Features.Stock.Commands.SetReorderPoint;

public sealed record SetReorderPointCommand(
    Guid VariantId,
    Guid WarehouseId,
    int ReorderPoint) : ICommand;
