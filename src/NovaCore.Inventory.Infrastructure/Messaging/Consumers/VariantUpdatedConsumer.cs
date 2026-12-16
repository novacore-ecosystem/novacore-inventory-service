using MediatR;

using NovaCore.BuildingBlock.Contract.Products.Events;
using NovaCore.Inventory.Application.Features.Catalog.Commands.UpsertStockItem;
using NovaCore.Inventory.Domain.Stock;
using NovaCore.Inventory.Infrastructure.Messaging.Configuration;
using NovaCore.Inventory.Infrastructure.Tenancy;

namespace NovaCore.Inventory.Infrastructure.Messaging.Consumers;

/// <summary>
/// Keeps a variant in step with the catalog
/// </summary>
public sealed class VariantUpdatedConsumer(
    ITenantRunner tenantRunner,
    IOptions<MessagingSourceSettings> sources)
    : SentCommandConsumer<VariantUpdatedIntegrationEvent>(
        tenantRunner,
        sources.Value.Product)
{
    protected override IBaseRequest ToCommand(
        VariantUpdatedIntegrationEvent received)
    {
        var components = received.Components
            .Select(x => new ComponentData(x.VariantId, x.Quantity))
            .ToList();
        var snapshot = new ItemSnapshot(
            received.ProductId,
            received.Sku,
            received.ProductName,
            received.VariationName,
            received.TracksStock,
            received.Status == "Active",
            components,
            received.PublishedAt);

        return new UpsertStockItemCommand(received.VariantId, snapshot);
    }
}
