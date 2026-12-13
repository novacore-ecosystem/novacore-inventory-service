using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Documents.Commands.CancelDocument;

namespace NovaCore.Inventory.API.Endpoints.Documents;

public sealed class CancelDocumentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/documents/{id:guid}/cancel", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CancelDocumentCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Documents")
        .RequirePermissions(InventoryPermissions.Stock.Manage)
        .WithSummary("Inventory_CancelDocument")
        .WithDisplayName("Cancel Document API")
        .Produces<ApiResponse<bool>>();
    }
}
