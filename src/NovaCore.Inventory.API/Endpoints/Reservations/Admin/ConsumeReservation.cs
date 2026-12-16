using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Reservations.Commands.ConsumeReservation;
using NovaCore.Inventory.Domain.Reservations;

namespace NovaCore.Inventory.API.Endpoints.Reservations.Admin;

public sealed class ConsumeReservationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/reservations/{reference}/consume",
                async (
                    [FromRoute] string reference,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new ConsumeReservationCommand(reference);
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("Reservations (Admin)")
            .RequirePermissions(InventoryPermissions.Reservation.Manage)
            .WithSummary("Inventory_ConsumeReservation")
            .WithDisplayName("Consume Reservation API")
            .Produces<ApiResponse<bool>>();
    }
}
