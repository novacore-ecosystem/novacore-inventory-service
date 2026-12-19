namespace NovaCore.Inventory.Persistence.Configs;

public sealed class StockItemComponentConfig : IEntityTypeConfiguration<StockItemComponent>
{
    public void Configure(EntityTypeBuilder<StockItemComponent> builder)
    {
        builder.ToTable("stock_item_components");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder.HasIndex(x => x.ComponentVariantId);
    }
}
