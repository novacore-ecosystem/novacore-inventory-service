namespace NovaCore.Inventory.Domain.Warehouses;

/// <summary>
/// A place stock is kept.
/// </summary>
public sealed class Warehouse : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest code.</summary>
    public const int MaxCodeLength = 50;
    /// <summary>Longest name.</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest address.</summary>
    public const int MaxAddressLength = 500;

    /// <summary>Unique code.</summary>
    public string Code { get; private set; } = string.Empty;
    /// <summary>Display name.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Where it is.</summary>
    public string Address { get; private set; } = string.Empty;
    /// <summary>Whether stock can move in and out.</summary>
    public bool IsActive { get; private set; } = true;
    /// <summary>Whether it is used when none is named.</summary>
    public bool IsDefault { get; private set; }

    private Warehouse()
    {
    }

    #region Definition

    // Identity, place and whether it is in use.

    /// <summary>
    /// Creates a warehouse.
    /// </summary>
    /// <param name="code">Code</param>
    /// <param name="name">Name</param>
    /// <param name="address">Address</param>
    /// <returns>The warehouse</returns>
    public static Warehouse Create(
        string code,
        string name,
        string? address = null)
    {
        var trimmedCode = Guard.Required(
            code,
            MaxCodeLength,
            "Code");
        var warehouse = new Warehouse
        {
            Id = Guid.CreateVersion7(),
            Code = trimmedCode.ToUpperInvariant(),
        };
        warehouse.Describe(name, address);

        return warehouse;
    }

    /// <summary>
    /// Changes what is shown.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="address">Address</param>
    public void Describe(
        string name,
        string? address)
    {
        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Address = Guard.Optional(
            address,
            MaxAddressLength,
            "Address");
    }

    /// <summary>
    /// Takes the warehouse into or out of use.
    /// </summary>
    /// <param name="isActive">Is active</param>
    public void SetActive(bool isActive)
    {
        if (!isActive && IsDefault)
            throw ExceptionFactory.InvalidState("Name another default warehouse first.");

        IsActive = isActive;
    }

    /// <summary>
    /// Makes this the default warehouse or stops it being one.
    /// </summary>
    /// <param name="isDefault">Is default</param>
    public void MarkDefault(bool isDefault)
    {
        if (isDefault && !IsActive)
            throw ExceptionFactory.InvalidState("The default warehouse must be in use.");

        IsDefault = isDefault;
    }

    #endregion
}
