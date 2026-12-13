namespace NovaCore.Inventory.Application.Features.Warehouses.Commands.CreateWarehouse;

public sealed class CreateWarehouseValidator : AbstractValidator<CreateWarehouseCommand>
{
    public CreateWarehouseValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(Warehouse.MaxCodeLength);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Warehouse.MaxNameLength);

        RuleFor(x => x.Address)
            .MaximumLength(Warehouse.MaxAddressLength);
    }
}
