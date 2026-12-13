using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Documents.Common;

namespace NovaCore.Inventory.Application.Features.Documents.Queries.GetDocument;

public sealed class GetDocumentHandler(
    IStockDocumentStore documentStore) : IQueryHandler<GetDocumentQuery, DocumentDto>
{
    public async Task<DocumentDto> Handle(
        GetDocumentQuery request,
        CancellationToken ct = default)
    {
        var document = await documentStore.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(StockDocument), request.Id);

        return DocumentDto.From(document);
    }
}
