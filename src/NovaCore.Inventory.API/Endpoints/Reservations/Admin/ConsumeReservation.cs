using NovaCore.Inventory.Application.Features.Reservations.Commands.ConsumeReservation;
using NovaCore.Inventory.Domain.Reservations;

namespace NovaCore.Inventory.API.Endpoints.Reservations.Admin;

public sealed class ConsumeReservationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Consume Reservation API",
        "",
        "## User story",
        "As a user with the right permission, I can consume reservation.",
        "",
        "## Notes",
        "- Requires permission `inventory-reservation:manage`.",
        "- Route values: `reference`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/reservations/{reference}/consume", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
