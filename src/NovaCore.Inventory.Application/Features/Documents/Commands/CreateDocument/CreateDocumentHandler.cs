using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Documents.Common;

namespace NovaCore.Inventory.Application.Features.Documents.Commands.CreateDocument;

public sealed class CreateDocumentHandler(
    IStockTransaction stockTransaction,
    IStockDocumentStore documentStore,
    DocumentPoster documentPoster) : ICommandHandler<CreateDocumentCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateDocumentCommand request,
        CancellationToken ct = default)
    {
        var id = await stockTransaction.RunAsync(
            async token => await CreateAsync(request, token),
            ct);

        return id;
    }

    /// <summary>
    /// Drafts the document and posts it when asked to.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Id of the document</returns>
    private async Task<Guid> CreateAsync(
        CreateDocumentCommand request,
        CancellationToken ct)
    {
        var document = StockDocument.Create(
            request.Type,
            request.WarehouseId,
            request.TargetWarehouseId,
            request.Note,
            request.Lines);
        documentStore.Add(document);

        if (request.Confirm)
            await documentPoster.PostAsync(document, ct);
        else
            await documentPoster.EnsureAllowedAsync(document, ct);

        return document.Id;
    }
}
