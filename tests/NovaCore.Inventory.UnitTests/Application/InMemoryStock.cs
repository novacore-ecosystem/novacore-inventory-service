using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Domain.Reservations;
using NovaCore.Inventory.Domain.Stock;
using NovaCore.Inventory.Domain.Warehouses;

namespace NovaCore.Inventory.UnitTests.Application;

internal sealed class InMemoryStock : IStockStore, IReservationStore, IWarehouseStore
{
    public List<StockItem> Items { get; } = [];
    public List<StockLevel> Levels { get; } = [];
    public List<StockMovement> Movements { get; } = [];
    public List<Reservation> Reservations { get; } = [];
    public List<Warehouse> Warehouses { get; } = [];

    public Task<IReadOnlyList<StockItem>> ListItemsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<StockItem>>([.. Items.Where(x => variantIds.Contains(x.Id))]);

    public Task<IReadOnlyList<StockItem>> ListItemsByProductAsync(
        Guid productId,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<StockItem>>([.. Items.Where(x => x.ProductId == productId)]);

    public Task<IReadOnlyList<StockLevel>> ListLevelsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<StockLevel>>([.. Levels.Where(x => variantIds.Contains(x.VariantId))]);

    public Task<IReadOnlyList<StockLevel>> ListWarehouseLevelsAsync(
        Guid warehouseId,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<StockLevel>>([.. Levels.Where(x => x.WarehouseId == warehouseId)]);

    public void Add(StockItem item) => Items.Add(item);
    public void Add(StockLevel level) => Levels.Add(level);
    public void Add(StockMovement movement) => Movements.Add(movement);

    Task<Reservation?> IReservationStore.FindAsync(
        string reference,
        CancellationToken ct)
        => Task.FromResult(
            Reservations.FirstOrDefault(x => x.Reference == reference));

    public void Add(Reservation reservation) => Reservations.Add(reservation);

    Task<Warehouse?> IWarehouseStore.FindAsync(Guid id, CancellationToken ct)
        => Task.FromResult(Warehouses.FirstOrDefault(x => x.Id == id));

    public Task<Warehouse?> FindDefaultAsync(CancellationToken ct = default)
        => Task.FromResult(Warehouses.FirstOrDefault(x => x.IsDefault));

    public Task<IReadOnlyList<Warehouse>> ListAsync(
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<Warehouse>>([.. Warehouses]);

    public Task<bool> IsCodeTakenAsync(
        string code,
        CancellationToken ct = default)
        => Task.FromResult(Warehouses.Any(x => x.Code == code));

    public void Add(Warehouse warehouse) => Warehouses.Add(warehouse);
}
