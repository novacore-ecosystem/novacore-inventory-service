namespace NovaCore.Inventory.Persistence.Configs;

public sealed class StockLevelConfig : IEntityTypeConfiguration<StockLevel>
{
    public void Configure(EntityTypeBuilder<StockLevel> builder)
    {
        builder.ToTable("stock_levels");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.WarehouseId, x.VariantId })
            .IsUnique();
        builder.HasIndex(x => x.VariantId);

        builder.ConfigureCommonFields();
    }
}
