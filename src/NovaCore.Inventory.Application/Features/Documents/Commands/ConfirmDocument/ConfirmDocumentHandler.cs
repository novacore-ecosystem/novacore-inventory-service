using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Documents.Common;

namespace NovaCore.Inventory.Application.Features.Documents.Commands.ConfirmDocument;

public sealed class ConfirmDocumentHandler(
    IStockTransaction stockTransaction,
    IStockDocumentStore documentStore,
    DocumentPoster documentPoster) : ICommandHandler<ConfirmDocumentCommand>
{
    public async Task Handle(
        ConfirmDocumentCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await ConfirmAsync(request, token),
            ct);
    }

    /// <summary>
    /// Posts a draft.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> ConfirmAsync(
        ConfirmDocumentCommand request,
        CancellationToken ct)
    {
        var document = await documentStore.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(StockDocument), request.Id);

        await documentPoster.PostAsync(document, ct);

        return true;
    }
}
