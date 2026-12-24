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
    private readonly string[] API_DESC = [
        "# Create Document API",
        "",
        "## User story",
        "As a stock manager, I record goods coming in, going out, moving between warehouses or being adjusted.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:manage`.",
        "- `lines` needs at least one item, each variant once. Quantities must be at least 1; only an adjustment may be negative.",
        "- A transfer needs `targetWarehouseId` different from `warehouseId`; other types must not have one.",
        "- Send `confirm` true to apply the document at once, otherwise it stays a draft.",
        "",
        "## Values",
        "- `type`: `Receipt` | `Issue` | `Transfer` | `Adjustment`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/documents", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
