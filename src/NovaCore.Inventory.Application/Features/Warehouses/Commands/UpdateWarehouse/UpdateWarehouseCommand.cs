namespace NovaCore.Inventory.Application.Features.Warehouses.Commands.UpdateWarehouse;

public sealed record UpdateWarehouseCommand(
    Guid Id,
    string Name,
    string? Address,
    bool IsActive,
    bool IsDefault) : ICommand;
