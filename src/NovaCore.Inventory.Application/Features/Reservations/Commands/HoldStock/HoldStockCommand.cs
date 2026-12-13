using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Reservations.Commands.HoldStock;

public sealed record HoldStockCommand(
    string Reference,
    IReadOnlyList<Demand> Items) : ICommand<HoldResult>;
