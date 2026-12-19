using Grpc.Core;

using NovaCore.BuildingBlock.Contract.Grpc.Inventory.V1;
using NovaCore.Inventory.Application.Features.Reservations.Commands.CancelReservation;
using NovaCore.Inventory.Application.Features.Reservations.Commands.DeductStock;
using NovaCore.Inventory.Application.Features.Stock.Queries.GetAvailability;
using NovaCore.Inventory.Application.Features.Stock.Queries.GetProductAvailability;
using NovaCore.Inventory.Domain.Stock;

namespace NovaCore.Inventory.API.Grpc;

/// <summary>
/// Answers other services about stock and takes it for them
/// </summary>
public sealed class InventoryGrpcServiceImpl(
    ISender sender) : InventoryGrpcService.InventoryGrpcServiceBase
{
    public override async Task<GetProductStockResponse> GetProductStock(
        GetProductStockRequest request,
        ServerCallContext context)
    {
        var productId = ToId(request.ProductId);
        Guid? variantId = request.VariantId.Length > 0
            ? ToId(request.VariantId)
            : null;
        var query = new GetProductAvailabilityQuery(productId, variantId);
        var availability = await sender.Send(query, context.CancellationToken);

        var response = new GetProductStockResponse
        {
            ProductId = request.ProductId,
            TotalQuantity = availability.Quantity,
            IsUntracked = !availability.IsTracked,
        };
        if (variantId is not null)
            response.VariantId = request.VariantId;

        return response;
    }

    public override async Task<GetProductsStockResponse> GetProductsStock(
        GetProductsStockRequest request,
        ServerCallContext context)
    {
        var variantIds = request.VariantIds
            .Select(ToId)
            .ToList();
        var query = new GetAvailabilityQuery(variantIds);
        var availability = await sender.Send(query, context.CancellationToken);

        var response = new GetProductsStockResponse();
        var items = availability.Select(x => new VariantStock
        {
            VariantId = x.Key.ToString(),
            TotalQuantity = x.Value.Quantity,
            IsUntracked = !x.Value.IsTracked,
        });
        response.Items.AddRange(items);

        return response;
    }

    public override async Task<DeductStockResponse> DeductStock(
        DeductStockRequest request,
        ServerCallContext context)
    {
        var demands = request.Items
            .Select(x => new Demand(ToId(x.VariantId), x.Quantity))
            .ToList();
        var command = new DeductStockCommand(
            request.DeductionId,
            demands,
            request.Reason);
        var result = await sender.Send(command, context.CancellationToken);

        var response = new DeductStockResponse
        {
            Success = result.Success,
            FailureCode = result.FailureCode,
        };
        var shortages = result.Shortages.Select(x => new InsufficientStockItem
        {
            VariantId = x.VariantId.ToString(),
            RequestedQuantity = x.Requested,
            AvailableQuantity = x.Available,
        });
        response.InsufficientItems.AddRange(shortages);

        return response;
    }

    public override async Task<RestockStockResponse> RestockStock(
        RestockStockRequest request,
        ServerCallContext context)
    {
        var command = new CancelReservationCommand(
            request.DeductionId,
            request.Reason);
        await sender.Send(command, context.CancellationToken);

        return new RestockStockResponse
        {
            Success = true,
        };
    }

    /// <summary>
    /// Reads an id sent as text
    /// </summary>
    /// <param name="value">Text</param>
    /// <returns>The id</returns>
    private static Guid ToId(string value)
        => Guid.TryParse(value, out var id)
            ? id
            : throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    $"'{value}' is not an id."));
}
