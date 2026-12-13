namespace NovaCore.Inventory.Application.Features.Documents.Commands.CreateDocument;

public sealed class CreateDocumentValidator : AbstractValidator<CreateDocumentCommand>
{
    public CreateDocumentValidator()
    {
        RuleFor(x => x.Type)
            .IsInEnum();

        RuleFor(x => x.WarehouseId)
            .NotEmpty();

        RuleFor(x => x.Note)
            .MaximumLength(StockDocument.MaxNoteLength);

        RuleFor(x => x.Lines)
            .NotEmpty();

        RuleForEach(x => x.Lines)
            .Must(x => x.VariantId != Guid.Empty && x.UnitCost is null or >= 0)
            .WithMessage("Each line needs a variant, and a cost that is not negative.");
    }
}
