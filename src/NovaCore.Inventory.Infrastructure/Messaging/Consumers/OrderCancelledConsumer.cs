using MediatR;

using NovaCore.BuildingBlock.Contract.Orders.Events;
using NovaCore.Inventory.Application.Features.Reservations.Commands.CancelReservation;
using NovaCore.Inventory.Infrastructure.Messaging.Configuration;
using NovaCore.Inventory.Infrastructure.Tenancy;

namespace NovaCore.Inventory.Infrastructure.Messaging.Consumers;

/// <summary>
/// Puts back what a cancelled order had taken or set aside
/// </summary>
public sealed class OrderCancelledConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources)
    : SentCommandConsumer<OrderCancelledIntegrationEvent>(
        tenantRunner,
        sources.Value.Orders)
{
    protected override IBaseRequest ToCommand(
        OrderCancelledIntegrationEvent received)
        => new CancelReservationCommand(
            received.OrderId.ToString(),
            received.Reason);

    protected override Guid? ToTenantId(
        OrderCancelledIntegrationEvent received,
        IReadOnlyDictionary<string, string> headers)
        => base.ToTenantId(received, headers)
            ?? (received.TenantId == Guid.Empty
                ? null
                : received.TenantId);
}
