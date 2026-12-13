namespace NovaCore.Inventory.Application.Abstractions.Persistence;

public interface IInventoryReadService
{
    /// <summary>
    /// Lists quantities per variant and warehouse.
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>A page of rows</returns>
    Task<PaginatedResult<StockRow>> SearchStockAsync(
        StockFilter filter,
        CancellationToken ct = default);

    /// <summary>
    /// Lists ledger entries, newest first.
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>A page of entries</returns>
    Task<PaginatedResult<StockMovement>> SearchMovementsAsync(
        MovementFilter filter,
        CancellationToken ct = default);

    /// <summary>
    /// Lists documents with their lines, newest first.
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>A page of documents</returns>
    Task<PaginatedResult<StockDocument>> SearchDocumentsAsync(
        DocumentFilter filter,
        CancellationToken ct = default);

    /// <summary>
    /// Lists counts with their lines, newest first.
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>A page of counts</returns>
    Task<PaginatedResult<StockCount>> SearchCountsAsync(
        CountFilter filter,
        CancellationToken ct = default);
}
