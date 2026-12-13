namespace NovaCore.Inventory.Application.Common;

public sealed record HoldResult(
    bool Success,
    IReadOnlyList<Shortage> Shortages,
    string FailureCode = "")
{
    /// <summary>
    /// The request was carried out.
    /// </summary>
    /// <returns>The result</returns>
    public static HoldResult Done() => new(true, []);

    /// <summary>
    /// There is not enough of something.
    /// </summary>
    /// <param name="shortages">Shortages</param>
    /// <returns>The result</returns>
    public static HoldResult Short(IReadOnlyList<Shortage> shortages) => new(
        false,
        shortages,
        "InsufficientStock");

    /// <summary>
    /// The reference was already given up.
    /// </summary>
    /// <returns>The result</returns>
    public static HoldResult Gone() => new(
        false,
        [],
        "AlreadyReleased");
}
