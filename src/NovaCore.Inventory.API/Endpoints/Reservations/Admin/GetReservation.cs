using NovaCore.Inventory.Application.Common.Permissions;
using NovaCore.Inventory.Application.Features.Reservations.Common;
using NovaCore.Inventory.Application.Features.Reservations.Queries.GetReservation;
using NovaCore.Inventory.Domain.Reservations;

namespace NovaCore.Inventory.API.Endpoints.Reservations.Admin;

public sealed class GetReservationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/reservations/{reference}",
                async (
                    [FromRoute] string reference,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetReservationQuery(reference);
                    var result = await sender.Send(query, ct);
                    return ApiResponse<ReservationDto>.Ok(result);
                })
            .WithTags("Reservations (Admin)")
            .RequirePermissions(InventoryPermissions.Reservation.View)
            .WithSummary("Inventory_GetReservation")
            .WithDisplayName("Get Reservation API")
            .Produces<ApiResponse<ReservationDto>>();
    }
}
