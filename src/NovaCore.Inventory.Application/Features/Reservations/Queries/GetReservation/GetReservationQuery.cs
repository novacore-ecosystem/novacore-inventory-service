using NovaCore.Inventory.Application.Features.Reservations.Common;

namespace NovaCore.Inventory.Application.Features.Reservations.Queries.GetReservation;

public sealed record GetReservationQuery(
    string Reference) : IQuery<ReservationDto>;
