namespace NovaCore.Inventory.Application.Features.Warehouses.Common;

public sealed record WarehouseDto(
    Guid Id,
    string Code,
    string Name,
    string Address,
    bool IsActive,
    bool IsDefault)
{
    /// <summary>
    /// Shapes a warehouse for the caller.
    /// </summary>
    /// <param name="warehouse">Warehouse</param>
    /// <returns>The shape</returns>
    public static WarehouseDto From(Warehouse warehouse) => new(
        warehouse.Id,
        warehouse.Code,
        warehouse.Name,
        warehouse.Address,
        warehouse.IsActive,
        warehouse.IsDefault);
}
