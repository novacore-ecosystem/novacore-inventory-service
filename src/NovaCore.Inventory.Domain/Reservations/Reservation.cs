namespace NovaCore.Inventory.Domain.Reservations;

/// <summary>
/// Stock held for one buyer under a reference, usually an order id
/// </summary>
public sealed class Reservation : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest reference</summary>
    public const int MaxReferenceLength = 100;
    /// <summary>Longest reason</summary>
    public const int MaxReasonLength = 500;

    /// <summary>Who the stock is held for</summary>
    public string Reference { get; private set; } = string.Empty;
    /// <summary>State of the hold</summary>
    public ReservationStatus Status { get; private set; }
    /// <summary>Why it is in this state</summary>
    public string Reason { get; private set; } = string.Empty;
    /// <summary>When it stopped holding stock</summary>
    public DateTime? ClosedAt { get; private set; }
    /// <summary>Quantities held, empty when nothing is counted</summary>
    public ICollection<ReservationLine> Lines { get; private set; } = [];

    private Reservation()
    {
    }

    #region Lifecycle

    // Held, then either sold or released; a failed hold can be tried again

    /// <summary>
    /// Creates a hold that has nothing yet
    /// </summary>
    /// <param name="reference">Reference</param>
    /// <returns>The reservation</returns>
    public static Reservation Open(string reference)
        => new()
        {
            Id = Guid.CreateVersion7(),
            Reference = Guard.Required(
                reference,
                MaxReferenceLength,
                "Reference"),
            Status = ReservationStatus.Active,
        };

    /// <summary>
    /// Records what was set aside
    /// </summary>
    /// <param name="allocations">Allocations</param>
    public void Hold(IReadOnlyList<Allocation> allocations)
    {
        Status = ReservationStatus.Active;
        Reason = string.Empty;
        ClosedAt = null;
        Lines.Clear();
        foreach (var allocation in allocations)
            Lines.Add(ReservationLine.Create(Id, allocation));
    }

    /// <summary>
    /// Records that the stock was not there
    /// </summary>
    /// <param name="reason">Reason</param>
    /// <param name="at">When</param>
    public void Fail(
        string reason,
        DateTime at)
    {
        Lines.Clear();
        Close(
            ReservationStatus.Failed,
            reason,
            at);
    }

    /// <summary>
    /// Records that the stock left
    /// </summary>
    /// <param name="at">When</param>
    public void Consume(DateTime at)
    {
        if (Status != ReservationStatus.Active)
            throw ExceptionFactory.InvalidStatus($"A {Status} reservation cannot be consumed.");

        Close(
            ReservationStatus.Consumed,
            reason: null,
            at);
    }

    /// <summary>
    /// Ends the hold, or records that the sale was undone
    /// </summary>
    /// <param name="reason">Reason</param>
    /// <param name="at">When</param>
    public void Release(
        string? reason,
        DateTime at)
        => Close(
            ReservationStatus.Released,
            reason,
            at);

    #endregion

    /// <summary>
    /// Moves to a state that holds nothing
    /// </summary>
    /// <param name="status">Status</param>
    /// <param name="reason">Reason</param>
    /// <param name="at">When</param>
    private void Close(
        ReservationStatus status,
        string? reason,
        DateTime at)
    {
        var text = reason?.Trim() ?? string.Empty;
        Reason = text.Length > MaxReasonLength
            ? text[..MaxReasonLength]
            : text;
        Status = status;
        ClosedAt = at;
    }
}
