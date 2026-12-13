namespace NovaCore.Inventory.Application.Features.Counts.Commands.StartCount;

public sealed class StartCountValidator : AbstractValidator<StartCountCommand>
{
    public StartCountValidator()
    {
        RuleFor(x => x.WarehouseId)
            .NotEmpty();

        RuleFor(x => x.Note)
            .MaximumLength(StockCount.MaxNoteLength);
    }
}
