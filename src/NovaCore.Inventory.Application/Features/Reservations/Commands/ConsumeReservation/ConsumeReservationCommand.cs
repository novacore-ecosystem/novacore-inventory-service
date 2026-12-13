namespace NovaCore.Inventory.Application.Features.Reservations.Commands.ConsumeReservation;

public sealed record ConsumeReservationCommand(string Reference) : ICommand;
