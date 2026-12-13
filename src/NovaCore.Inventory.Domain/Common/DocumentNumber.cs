namespace NovaCore.Inventory.Domain.Common;

internal static class DocumentNumber
{
    private const int _tailLength = 8;

    /// <summary>
    /// Makes a readable number out of the kind, the day and the id.
    /// </summary>
    /// <param name="prefix">Kind</param>
    /// <param name="id">Id</param>
    /// <returns>The number</returns>
    internal static string Next(
        string prefix,
        Guid id)
    {
        var tail = id.ToString("N")[^_tailLength..].ToUpperInvariant();

        return $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{tail}";
    }
}
