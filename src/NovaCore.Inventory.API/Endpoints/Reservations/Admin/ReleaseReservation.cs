using NovaCore.Inventory.Application.Features.Reservations.Commands.ReleaseReservation;
using NovaCore.Inventory.Domain.Reservations;

namespace NovaCore.Inventory.API.Endpoints.Reservations.Admin;

public sealed record ReleaseReservationRequest(string? Reason);

public sealed class ReleaseReservationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Release Reservation API",
        "",
        "## User story",
        "As a user with the right permission, I can release reservation.",
        "",
        "## Notes",
        "- Requires permission `inventory-reservation:manage`.",
        "- Route values: `reference`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/reservations/{reference}/release", async (
            [FromRoute] string reference,
            [FromBody] ReleaseReservationRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ReleaseReservationCommand(
                reference,
                request.Reason);
            await sender.Send(command, ct);
            return ApiResponse<bool>.Ok(true);
        })
        .WithTags("Reservations (Admin)")
        .RequirePermissions(InventoryPermissions.Reservation.Manage)
        .WithSummary("Inventory_ReleaseReservation")
        .WithDisplayName("Release Reservation API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
