namespace NovaCore.Inventory.Application.Abstractions.Persistence;

public interface IWarehouseStore
{
    /// <summary>
    /// Reads a warehouse to show or change it.
    /// </summary>
    /// <param name="id">Warehouse id</param>
    /// <returns>The warehouse, or null</returns>
    Task<Warehouse?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the default warehouse.
    /// </summary>
    /// <returns>The warehouse, or null when none is set</returns>
    Task<Warehouse?> FindDefaultAsync(CancellationToken ct = default);

    /// <summary>
    /// Lists every warehouse by code.
    /// </summary>
    /// <returns>A collection of warehouses</returns>
    Task<IReadOnlyList<Warehouse>> ListAsync(CancellationToken ct = default);

    /// <summary>
    /// Whether a code is in use.
    /// </summary>
    /// <param name="code">Code</param>
    /// <returns>True when taken</returns>
    Task<bool> IsCodeTakenAsync(
        string code,
        CancellationToken ct = default);

    /// <summary>
    /// Marks a warehouse to be saved.
    /// </summary>
    /// <param name="warehouse">Warehouse</param>
    void Add(Warehouse warehouse);
}
