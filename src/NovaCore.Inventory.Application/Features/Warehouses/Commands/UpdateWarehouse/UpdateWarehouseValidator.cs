namespace NovaCore.Inventory.Application.Features.Warehouses.Commands.UpdateWarehouse;

public sealed class UpdateWarehouseValidator : AbstractValidator<UpdateWarehouseCommand>
{
    public UpdateWarehouseValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(Warehouse.MaxNameLength);

        RuleFor(x => x.Address)
            .MaximumLength(Warehouse.MaxAddressLength);
    }
}
