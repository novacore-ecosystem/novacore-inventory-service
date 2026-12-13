namespace NovaCore.Inventory.Application.Abstractions.Persistence;

public interface IStockTransaction
{
    /// <summary>
    /// Runs work and saves it as one; the work runs again when another change got in first.
    /// </summary>
    /// <param name="work">Work that reads, then changes</param>
    /// <returns>What the work returns</returns>
    Task<T> RunAsync<T>(
        Func<CancellationToken, Task<T>> work,
        CancellationToken ct = default);
}
