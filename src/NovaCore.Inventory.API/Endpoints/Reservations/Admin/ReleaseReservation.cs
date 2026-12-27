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
        "As an order service, I give the held stock back, for example when an order is cancelled.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:reservations:release`.",
        "- Route values: `reference`.",
        "- Only an active reservation can be released (409 otherwise). `reason` is optional.",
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
        .RequirePermissions(InventoryPermissions.Reservation.Release)
        .WithSummary("Inventory_ReleaseReservation")
        .WithDisplayName("Release Reservation API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
