namespace NovaCore.Inventory.Application.Features.Counts.Commands.RecordCount;

public sealed class RecordCountValidator : AbstractValidator<RecordCountCommand>
{
    public RecordCountValidator()
    {
        RuleFor(x => x.Lines)
            .NotEmpty();

        RuleForEach(x => x.Lines)
            .Must(x => x.Counted >= 0)
            .WithMessage("A counted quantity cannot be negative.");
    }
}
