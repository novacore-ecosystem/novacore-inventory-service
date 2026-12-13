using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Documents.Commands.ConfirmDocument;

namespace NovaCore.Inventory.API.Endpoints.Documents;

public sealed class ConfirmDocumentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/documents/{id:guid}/confirm", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ConfirmDocumentCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Documents")
        .RequirePermissions(InventoryPermissions.Stock.Manage)
        .WithSummary("Inventory_ConfirmDocument")
        .WithDisplayName("Confirm Document API")
        .Produces<ApiResponse<bool>>();
    }
}
