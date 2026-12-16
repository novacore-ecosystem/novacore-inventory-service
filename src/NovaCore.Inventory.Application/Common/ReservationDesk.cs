using NovaCore.Inventory.Application.Abstractions.Persistence;

namespace NovaCore.Inventory.Application.Common;

/// <summary>
/// Holds, sells and returns stock under a reference; repeating a request changes nothing
/// </summary>
/// <remarks>
/// Every method expects to run inside a stock transaction, which saves.
/// </remarks>
public sealed class ReservationDesk(
    IReservationStore reservationStore,
    IStockStore stockStore,
    IWarehouseStore warehouseStore,
    DefaultWarehouse defaultWarehouse,
    TimeProvider timeProvider)
{
    /// <summary>
    /// Sets stock aside
    /// </summary>
    /// <param name="reference">Reference</param>
    /// <param name="demands">What is wanted</param>
    /// <returns>The result; a shortage is remembered as a failed reservation</returns>
    public async Task<HoldResult> HoldAsync(
        string reference,
        IReadOnlyCollection<Demand> demands,
        CancellationToken ct)
    {
        var existing = await reservationStore.FindAsync(reference, ct);
        if (existing?.Status is ReservationStatus.Active or ReservationStatus.Consumed)
            return HoldResult.Done();
        if (existing?.Status == ReservationStatus.Released)
            return HoldResult.Gone();

        var reservation = existing ?? Open(reference);
        var plan = await PlanAsync(demands, ct);
        if (!plan.IsComplete)
        {
            reservation.Fail("Not enough stock.", Now());
            return HoldResult.Short(plan.Shortages);
        }

        var context = Context(reference, note: null);
        foreach (var allocation in plan.Allocations)
        {
            var movement = allocation.Level.Reserve(
                allocation.Quantity,
                context);
            stockStore.Add(movement);
        }

        reservation.Hold(plan.Allocations);

        return HoldResult.Done();
    }

    /// <summary>
    /// Takes stock out at once, or sells what the reference already holds
    /// </summary>
    /// <param name="reference">Reference</param>
    /// <param name="demands">What is wanted</param>
    /// <param name="note">Note</param>
    /// <returns>The result; a shortage leaves nothing behind so it can be asked again</returns>
    public async Task<HoldResult> DeductAsync(
        string reference,
        IReadOnlyCollection<Demand> demands,
        string? note,
        CancellationToken ct)
    {
        var existing = await reservationStore.FindAsync(reference, ct);
        if (existing?.Status == ReservationStatus.Consumed)
            return HoldResult.Done();
        if (existing?.Status == ReservationStatus.Released)
            return HoldResult.Gone();
        if (existing?.Status == ReservationStatus.Active)
        {
            await SellAsync(existing, ct);
            return HoldResult.Done();
        }

        var plan = await PlanAsync(demands, ct);
        if (!plan.IsComplete)
            return HoldResult.Short(plan.Shortages);

        var context = Context(reference, note);
        foreach (var allocation in plan.Allocations)
        {
            var movement = allocation.Level.Remove(
                MovementType.Sale,
                allocation.Quantity,
                context);
            stockStore.Add(movement);
        }

        var reservation = existing ?? Open(reference);
        reservation.Hold(plan.Allocations);
        reservation.Consume(Now());

        return HoldResult.Done();
    }

    /// <summary>
    /// Sells what an active reservation holds
    /// </summary>
    /// <param name="reservation">Reservation</param>
    public async Task SellAsync(
        Reservation reservation,
        CancellationToken ct)
    {
        var book = await LevelBook.OpenAsync(
            stockStore,
            reservation.Lines.Select(x => x.VariantId),
            ct);
        var context = Context(reservation.Reference, note: null);
        foreach (var line in reservation.Lines)
        {
            var level = book.Get(line.WarehouseId, line.VariantId);
            var movement = level.Sell(line.Quantity, context);
            stockStore.Add(movement);
        }

        reservation.Consume(Now());
    }

    /// <summary>
    /// Puts what an active reservation holds back on sale
    /// </summary>
    /// <param name="reservation">Reservation</param>
    /// <param name="reason">Reason</param>
    public async Task ReleaseAsync(
        Reservation reservation,
        string? reason,
        CancellationToken ct)
    {
        var book = await LevelBook.OpenAsync(
            stockStore,
            reservation.Lines.Select(x => x.VariantId),
            ct);
        var context = Context(reservation.Reference, reason);
        foreach (var line in reservation.Lines)
        {
            var level = book.Get(line.WarehouseId, line.VariantId);
            var movement = level.Release(line.Quantity, context);
            stockStore.Add(movement);
        }

        reservation.Release(reason, Now());
    }

    /// <summary>
    /// Undoes whatever was done under a reference, and refuses it from now on
    /// </summary>
    /// <param name="reference">Reference</param>
    /// <param name="reason">Reason</param>
    public async Task CancelAsync(
        string reference,
        string? reason,
        CancellationToken ct)
    {
        var reservation = await reservationStore.FindAsync(reference, ct)
            ?? Open(reference);

        switch (reservation.Status)
        {
            case ReservationStatus.Active:
                await ReleaseAsync(
                    reservation,
                    reason,
                    ct);
                break;
            case ReservationStatus.Consumed:
                await ReturnAsync(
                    reservation,
                    reason,
                    ct);
                break;
            case ReservationStatus.Failed:
                reservation.Release(reason, Now());
                break;
        }
    }

    /// <summary>
    /// Takes back what was sold
    /// </summary>
    /// <param name="reservation">Reservation</param>
    /// <param name="reason">Reason</param>
    private async Task ReturnAsync(
        Reservation reservation,
        string? reason,
        CancellationToken ct)
    {
        var book = await LevelBook.OpenAsync(
            stockStore,
            reservation.Lines.Select(x => x.VariantId),
            ct);
        var context = Context(reservation.Reference, reason);
        foreach (var line in reservation.Lines)
        {
            var level = book.Get(line.WarehouseId, line.VariantId);
            var movement = level.Add(
                MovementType.Return,
                line.Quantity,
                context);
            stockStore.Add(movement);
        }

        reservation.Release(reason, Now());
    }

    /// <summary>
    /// Starts a reservation; a new one with nothing in it cancels cleanly
    /// </summary>
    /// <param name="reference">Reference</param>
    /// <returns>The reservation</returns>
    private Reservation Open(string reference)
    {
        var reservation = Reservation.Open(reference);
        reservationStore.Add(reservation);

        return reservation;
    }

    /// <summary>
    /// Works out where the stock would come from
    /// </summary>
    /// <param name="demands">What is wanted</param>
    /// <returns>The plan, including variants that are unknown</returns>
    private async Task<AllocationPlan> PlanAsync(
        IReadOnlyCollection<Demand> demands,
        CancellationToken ct)
    {
        var demandedIds = demands
            .Select(x => x.VariantId)
            .Distinct()
            .ToList();
        var demanded = await stockStore.ListItemsAsync(demandedIds, ct);
        var partIds = demanded
            .SelectMany(x => x.Components)
            .Select(x => x.ComponentVariantId)
            .Distinct()
            .Except(demandedIds)
            .ToList();
        var parts = await stockStore.ListItemsAsync(partIds, ct);
        var items = demanded
            .Concat(parts)
            .ToDictionary(x => x.Id);
        var (counted, unknown) = StockAllocator.Expand(demands, items);

        var fallback = await defaultWarehouse.EnsureAsync(ct);
        var warehouses = await warehouseStore.ListAsync(ct);
        var activeIds = warehouses
            .Where(x => x.IsActive)
            .Select(x => x.Id)
            .ToHashSet();
        var countedIds = counted
            .Select(x => x.VariantId)
            .ToList();
        var levels = await stockStore.ListLevelsAsync(countedIds, ct);
        var usable = levels
            .Where(x => activeIds.Contains(x.WarehouseId))
            .ToList();

        var known = counted
            .Where(x => unknown.All(u => u.VariantId != x.VariantId))
            .ToList();
        var plan = StockAllocator.Allocate(
            known,
            usable,
            fallback.Id);

        return plan with { Shortages = [.. unknown, .. plan.Shortages] };
    }

    /// <summary>
    /// Describes why the ledger is written
    /// </summary>
    /// <param name="reference">Reference</param>
    /// <param name="note">Note</param>
    /// <returns>The context</returns>
    private MovementContext Context(
        string reference,
        string? note)
        => new(
            reference,
            Now(),
            note);

    /// <summary>
    /// Current time
    /// </summary>
    /// <returns>UTC time</returns>
    private DateTime Now() => timeProvider.GetUtcNow().UtcDateTime;
}
