using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Reservations.Commands.DeductStock;

public sealed record DeductStockCommand(
    string Reference,
    IReadOnlyList<Demand> Items,
    string? Note) : ICommand<HoldResult>;
