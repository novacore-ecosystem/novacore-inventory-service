namespace NovaCore.Inventory.Application.Features.Documents.Commands.CreateDocument;

public sealed record CreateDocumentCommand(
    DocumentType Type,
    Guid WarehouseId,
    Guid? TargetWarehouseId,
    string? Note,
    IReadOnlyList<DocumentLineData> Lines,
    bool Confirm) : ICommand<Guid>;
