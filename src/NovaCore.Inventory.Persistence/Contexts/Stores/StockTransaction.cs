using Npgsql;

using NovaCore.Inventory.Application.Abstractions.Persistence;
using NovaCore.Inventory.Persistence.Engine;

namespace NovaCore.Inventory.Persistence.Contexts.Stores;

public sealed class StockTransaction(
    InventoryDbContext context,
    IUnitOfWork unitOfWork) : IStockTransaction, IPersistenceService
{
    private const int _maxAttempts = 12;
    private const int _backoffStepMilliseconds = 20;

    public async Task<T> RunAsync<T>(
        Func<CancellationToken, Task<T>> work,
        CancellationToken ct = default)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                var result = await work(ct);
                await unitOfWork.SaveChangesAsync(ct);

                return result;
            }
            catch (DbUpdateException exception) when (attempt < _maxAttempts && IsCollision(exception))
            {
                context.ChangeTracker.Clear();

                // A random wait keeps the losers from colliding again all at once
                var delay = Random.Shared.Next(
                    _backoffStepMilliseconds * attempt);
                await Task.Delay(delay, ct);
            }
        }
    }

    /// <summary>
    /// Whether another change got in first
    /// </summary>
    /// <param name="exception">Failure of the save</param>
    /// <returns>True for a stale row or a row added twice</returns>
    private static bool IsCollision(DbUpdateException exception)
        => exception is DbUpdateConcurrencyException
            || exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
