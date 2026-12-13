namespace NovaCore.Inventory.Application.Features.Reservations.Commands.CancelReservation;

public sealed record CancelReservationCommand(
    string Reference,
    string? Reason) : ICommand;
