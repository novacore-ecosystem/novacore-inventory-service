namespace NovaCore.Inventory.Application.Features.Documents.Commands.CancelDocument;

public sealed record CancelDocumentCommand(Guid Id) : ICommand;
