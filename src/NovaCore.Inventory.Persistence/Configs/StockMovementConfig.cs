namespace NovaCore.Inventory.Persistence.Configs;

public sealed class StockMovementConfig : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("stock_movements");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Reference)
            .HasMaxLength(StockMovement.MaxReferenceLength)
            .IsRequired();

        builder
            .Property(x => x.Note)
            .HasMaxLength(StockMovement.MaxNoteLength)
            .IsRequired();

        builder.HasIndex(x => new { x.VariantId, x.OccurredAt });
        builder.HasIndex(x => new { x.WarehouseId, x.OccurredAt });
        builder.HasIndex(x => x.Reference);
    }
}
