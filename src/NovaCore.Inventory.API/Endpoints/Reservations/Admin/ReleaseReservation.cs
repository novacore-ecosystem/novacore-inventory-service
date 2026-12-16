using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Reservations.Commands.ReleaseReservation;
using NovaCore.Inventory.Domain.Reservations;

namespace NovaCore.Inventory.API.Endpoints.Reservations.Admin;

public sealed record ReleaseReservationRequest(string? Reason);

public sealed class ReleaseReservationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/reservations/{reference}/release",
                async (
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
            .Produces<ApiResponse<bool>>();
    }
}
