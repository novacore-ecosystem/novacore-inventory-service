namespace NovaCore.Inventory.Domain.Stock;

public sealed record MovementContext(
    string Reference,
    DateTime OccurredAt,
    string? Note = null);
