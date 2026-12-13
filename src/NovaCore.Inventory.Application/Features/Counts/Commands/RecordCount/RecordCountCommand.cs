namespace NovaCore.Inventory.Application.Features.Counts.Commands.RecordCount;

public sealed record CountedQuantity(
    Guid VariantId,
    int Counted);

public sealed record RecordCountCommand(
    Guid Id,
    IReadOnlyList<CountedQuantity> Lines) : ICommand;
