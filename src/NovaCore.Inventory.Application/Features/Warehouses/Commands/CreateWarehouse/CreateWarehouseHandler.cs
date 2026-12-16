using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Application.Common;

namespace NovaCore.Inventory.Application.Features.Warehouses.Commands.CreateWarehouse;

public sealed class CreateWarehouseHandler(
    IStockTransaction stockTransaction,
    IWarehouseStore warehouseStore,
    DefaultWarehouse defaultWarehouse) : ICommandHandler<CreateWarehouseCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateWarehouseCommand request,
        CancellationToken ct = default)
    {
        var id = await stockTransaction.RunAsync(
            async token => await CreateAsync(request, token),
            ct);

        return id;
    }

    /// <summary>
    /// Adds the warehouse after making sure the default one is in place
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Id of the warehouse</returns>
    private async Task<Guid> CreateAsync(
        CreateWarehouseCommand request,
        CancellationToken ct)
    {
        await defaultWarehouse.EnsureAsync(ct);

        var warehouse = Warehouse.Create(
            request.Code,
            request.Name,
            request.Address);
        var isCodeTaken = await warehouseStore.IsCodeTakenAsync(
            warehouse.Code,
            ct);
        if (isCodeTaken)
            throw new ConflictException($"Warehouse code {warehouse.Code} is already in use.");

        warehouseStore.Add(warehouse);

        return warehouse.Id;
    }
}
