namespace NovaCore.Inventory.Application.Features.Reservations.Commands.HoldStock;

public sealed class HoldStockValidator : AbstractValidator<HoldStockCommand>
{
    public HoldStockValidator()
    {
        RuleFor(x => x.Reference)
            .NotEmpty()
            .MaximumLength(Reservation.MaxReferenceLength);

        RuleFor(x => x.Items)
            .NotEmpty();

        RuleForEach(x => x.Items)
            .Must(x => x.VariantId != Guid.Empty && x.Quantity > 0)
            .WithMessage("Each item needs a variant and a quantity of at least one.");
    }
}
