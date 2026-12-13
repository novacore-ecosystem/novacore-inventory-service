namespace NovaCore.Inventory.Application.Features.Reservations.Commands.DeductStock;

public sealed class DeductStockValidator : AbstractValidator<DeductStockCommand>
{
    public DeductStockValidator()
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
