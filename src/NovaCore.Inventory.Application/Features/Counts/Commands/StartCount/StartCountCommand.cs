namespace NovaCore.Inventory.Application.Features.Counts.Commands.StartCount;

public sealed record StartCountCommand(
    Guid WarehouseId,
    string? Note,
    IReadOnlyList<Guid> VariantIds) : ICommand<Guid>;
