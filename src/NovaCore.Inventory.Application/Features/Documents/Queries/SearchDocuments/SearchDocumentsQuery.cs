using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Features.Documents.Common;

namespace NovaCore.Inventory.Application.Features.Documents.Queries.SearchDocuments;

public sealed record SearchDocumentsQuery(
    DocumentFilter Filter) : IQuery<PaginatedResult<DocumentDto>>;
