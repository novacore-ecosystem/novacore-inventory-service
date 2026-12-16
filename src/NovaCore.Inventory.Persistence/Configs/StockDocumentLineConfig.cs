namespace NovaCore.Inventory.Persistence.Configs;

public sealed class StockDocumentLineConfig : IEntityTypeConfiguration<StockDocumentLine>
{
    public void Configure(EntityTypeBuilder<StockDocumentLine> builder)
    {
        builder.ToTable("stock_document_lines");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.UnitCost)
            .HasPrecision(18, 2);
    }
}
