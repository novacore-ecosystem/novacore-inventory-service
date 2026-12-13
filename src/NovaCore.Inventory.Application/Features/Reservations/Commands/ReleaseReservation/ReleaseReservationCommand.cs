namespace NovaCore.Inventory.Application.Features.Reservations.Commands.ReleaseReservation;

public sealed record ReleaseReservationCommand(
    string Reference,
    string? Reason) : ICommand;
