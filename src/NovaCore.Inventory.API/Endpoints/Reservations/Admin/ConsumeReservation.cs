using NovaCore.Inventory.Application.Features.Reservations.Commands.ConsumeReservation;
using NovaCore.Inventory.Domain.Reservations;

namespace NovaCore.Inventory.API.Endpoints.Reservations.Admin;

public sealed class ConsumeReservationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Consume Reservation API",
        "",
        "## User story",
        "As an order service, I turn a reservation into a sale once the order is fulfilled.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:reservations:consume`.",
        "- Route values: `reference`.",
        "- `reference` is the key used when the stock was held. Only an active reservation can be consumed (409 otherwise).",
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
        .RequirePermissions(InventoryPermissions.Reservation.Consume)
        .WithSummary("Inventory_ConsumeReservation")
        .WithDisplayName("Consume Reservation API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
