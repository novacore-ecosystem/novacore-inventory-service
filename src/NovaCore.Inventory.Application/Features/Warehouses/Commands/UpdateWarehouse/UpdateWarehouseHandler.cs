using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Features.Warehouses.Commands.UpdateWarehouse;

public sealed class UpdateWarehouseHandler(
    IStockTransaction stockTransaction,
    IWarehouseStore warehouseStore) : ICommandHandler<UpdateWarehouseCommand>
{
    public async Task Handle(
        UpdateWarehouseCommand request,
        CancellationToken ct = default)
    {
        await stockTransaction.RunAsync(
            async token => await UpdateAsync(request, token),
            ct);
    }

    /// <summary>
    /// Applies the change; naming a new default takes it from the old one.
    /// </summary>
    /// <param name="request">Input of request</param>
    /// <returns>Always true</returns>
    private async Task<bool> UpdateAsync(
        UpdateWarehouseCommand request,
        CancellationToken ct)
    {
        var warehouse = await warehouseStore.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Warehouse), request.Id);
        if (warehouse.IsDefault && !request.IsDefault)
            throw new ConflictException("Name another default warehouse instead.");

        warehouse.Describe(request.Name, request.Address);

        if (request.IsDefault && !warehouse.IsDefault)
        {
            var previous = await warehouseStore.FindDefaultAsync(ct);
            previous?.MarkDefault(false);
            warehouse.SetActive(request.IsActive);
            warehouse.MarkDefault(true);

            return true;
        }

        warehouse.SetActive(request.IsActive);

        return true;
    }
}
