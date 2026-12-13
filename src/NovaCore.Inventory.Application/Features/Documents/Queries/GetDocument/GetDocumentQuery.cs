using NovaCore.Inventory.Application.Features.Documents.Common;

namespace NovaCore.Inventory.Application.Features.Documents.Queries.GetDocument;

public sealed record GetDocumentQuery(Guid Id) : IQuery<DocumentDto>;
