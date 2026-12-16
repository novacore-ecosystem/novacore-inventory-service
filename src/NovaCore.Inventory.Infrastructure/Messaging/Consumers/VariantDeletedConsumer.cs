using MediatR;

using NovaCore.BuildingBlock.Contract.Products.Events;
using NovaCore.Inventory.Application.Features.Catalog.Commands.RemoveStockItem;
using NovaCore.Inventory.Infrastructure.Messaging.Configuration;
using NovaCore.Inventory.Infrastructure.Tenancy;

namespace NovaCore.Inventory.Infrastructure.Messaging.Consumers;

/// <summary>
/// Stops counting a removed variant
/// </summary>
public sealed class VariantDeletedConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources)
    : SentCommandConsumer<VariantDeletedIntegrationEvent>(
        tenantRunner,
        sources.Value.Product)
{
    protected override IBaseRequest ToCommand(
        VariantDeletedIntegrationEvent received)
        => new RemoveStockItemCommand(
            received.ProductId,
            received.VariantId,
            received.PublishedAt);
}
