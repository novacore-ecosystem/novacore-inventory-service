namespace NovaCore.Inventory.Persistence.Configs;

public sealed class StockItemConfig : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("stock_items");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Sku)
            .HasMaxLength(StockItem.MaxSkuLength)
            .IsRequired();

        builder
            .Property(x => x.ProductName)
            .HasMaxLength(StockItem.MaxNameLength)
            .IsRequired();

        builder
            .Property(x => x.VariantName)
            .HasMaxLength(StockItem.MaxNameLength)
            .IsRequired();

        builder
            .HasMany(x => x.Components)
            .WithOne()
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Navigation(x => x.Components)
            .AutoInclude();

        builder.HasIndex(x => x.ProductId);

        builder.ConfigureCommonFields();
    }
}
