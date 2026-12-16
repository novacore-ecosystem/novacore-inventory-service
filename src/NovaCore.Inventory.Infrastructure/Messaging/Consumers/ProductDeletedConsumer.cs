using MediatR;

using NovaCore.BuildingBlock.Contract.Products.Events;
using NovaCore.Inventory.Application.Features.Catalog.Commands.RemoveProductStock;
using NovaCore.Inventory.Infrastructure.Messaging.Configuration;
using NovaCore.Inventory.Infrastructure.Tenancy;

namespace NovaCore.Inventory.Infrastructure.Messaging.Consumers;

/// <summary>
/// Stops counting the variants of a removed product
/// </summary>
public sealed class ProductDeletedConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources)
    : SentCommandConsumer<ProductDeletedIntegrationEvent>(
        tenantRunner,
        sources.Value.Product)
{
    protected override IBaseRequest ToCommand(
        ProductDeletedIntegrationEvent received)
        => new RemoveProductStockCommand(
            received.ProductId,
            received.PublishedAt);
}
