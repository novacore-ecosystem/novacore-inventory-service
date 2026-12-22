using NovaCore.Inventory.Application.Features.Stock.Queries.GetVariantStock;

namespace NovaCore.Inventory.API.Endpoints.Stock.Admin;

public sealed class GetVariantStockEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Variant Stock API",
        "",
        "## User story",
        "As a stock manager, I see the stock of one variant in every warehouse.",
        "",
        "## Notes",
        "- Requires permission `inventory-service:stocks:view`.",
        "- Route values: `variantId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/stock/variants/{variantId:guid}", async (
            [FromRoute] Guid variantId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetVariantStockQuery(variantId);
            var result = await sender.Send(query, ct);
            return ApiResponse<VariantStockDto>.Ok(result);
        })
        .WithTags("Stock (Admin)")
        .RequirePermissions(InventoryPermissions.Stock.View)
        .WithSummary("Inventory_GetVariantStock")
        .WithDisplayName("Get Variant Stock API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<VariantStockDto>>();
    }
}
