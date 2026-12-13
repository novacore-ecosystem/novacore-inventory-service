using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Documents.Commands.CancelDocument;

public sealed class CancelDocumentHandler(
    IStockTransaction stockTransaction,
    IStockDocumentStore documentStore) : ICommandHandler<CancelDocumentCommand>
{
    public async Task Handle(
        CancelDocumentCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await CancelAsync(request, token),
            ct);
    }

    /// <summary>
    /// Drops a draft.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> CancelAsync(
        CancelDocumentCommand request,
        CancellationToken ct)
    {
        var document = await documentStore.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(StockDocument), request.Id);

        document.Cancel();

        return true;
    }
}
