using MediatR;

using NovaCore.BuildingBlock.Contract.Orders.Events;
using NovaCore.Inventory.Application.Features.Reservations.Commands.HoldStock;
using NovaCore.Inventory.Domain.Stock;
using NovaCore.Inventory.Infrastructure.Messaging.Configuration;
using NovaCore.Inventory.Infrastructure.Tenancy;

namespace NovaCore.Inventory.Infrastructure.Messaging.Consumers;

/// <summary>
/// Sets stock aside for a new order, unless the order already took it
/// </summary>
public sealed class OrderCreatedConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources)
    : SentCommandConsumer<OrderCreatedIntegrationEvent>(
        tenantRunner,
        sources.Value.Orders)
{
    protected override IBaseRequest ToCommand(
        OrderCreatedIntegrationEvent received)
    {
        var items = received.Items
            .Select(x => new Demand(x.VariationId, x.Quantity))
            .ToList();

        return new HoldStockCommand(received.OrderId.ToString(), items);
    }

    protected override Guid? ToTenantId(
        OrderCreatedIntegrationEvent received,
        IReadOnlyDictionary<string, string> headers)
        => base.ToTenantId(received, headers)
            ?? (received.TenantId == Guid.Empty
                ? null
                : received.TenantId);
}
