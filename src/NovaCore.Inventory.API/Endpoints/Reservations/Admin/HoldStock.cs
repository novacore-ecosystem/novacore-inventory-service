using NovaCore.Inventory.Application.Common;
using NovaCore.Inventory.Application.Features.Reservations.Commands.HoldStock;
using NovaCore.Inventory.Domain.Reservations;
using NovaCore.Inventory.Domain.Stock;

namespace NovaCore.Inventory.API.Endpoints.Reservations.Admin;

public sealed record HoldStockRequest(
    string Reference,
    IReadOnlyList<Demand>? Items);

public sealed class HoldStockEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Hold Stock API",
        "",
        "## User story",
        "As a user with the right permission, I can hold stock.",
        "",
        "## Notes",
        "- Requires permission `inventory-reservation:manage`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/reservations", async (
            [FromBody] HoldStockRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new HoldStockCommand(
                request.Reference,
                request.Items ?? []);
            var result = await sender.Send(command, ct);
            return ApiResponse<HoldResult>.Ok(result);
        })
        .WithTags("Reservations (Admin)")
        .RequirePermissions(InventoryPermissions.Reservation.Manage)
        .WithSummary("Inventory_HoldStock")
        .WithDisplayName("Hold Stock API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<HoldResult>>();
    }
}
