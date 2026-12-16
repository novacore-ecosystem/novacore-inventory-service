using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Documents.Commands.CreateDocument;
using NovaCore.Inventory.Domain.Documents;

namespace NovaCore.Inventory.API.Endpoints.Documents.Admin;

public sealed record CreateDocumentRequest(
    DocumentType Type,
    Guid WarehouseId,
    Guid? TargetWarehouseId,
    string? Note,
    IReadOnlyList<DocumentLineData>? Lines,
    bool Confirm);

public sealed class CreateDocumentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/documents",
                async (
                    [FromBody] CreateDocumentRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateDocumentCommand(
                        request.Type,
                        request.WarehouseId,
                        request.TargetWarehouseId,
                        request.Note,
                        request.Lines ?? [],
                        request.Confirm);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Documents (Admin)")
            .RequirePermissions(InventoryPermissions.Stock.Manage)
            .WithSummary("Inventory_CreateDocument")
            .WithDisplayName("Create Document API")
            .Produces<ApiResponse<Guid>>();
    }
}
