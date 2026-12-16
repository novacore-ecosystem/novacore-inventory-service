namespace NovaCore.Inventory.Persistence.Configs;

public sealed class StockDocumentConfig : IEntityTypeConfiguration<StockDocument>
{
    public void Configure(EntityTypeBuilder<StockDocument> builder)
    {
        builder.ToTable("stock_documents");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Number)
            .HasMaxLength(StockDocument.MaxNumberLength)
            .IsRequired();

        builder
            .Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Note)
            .HasMaxLength(StockDocument.MaxNoteLength)
            .IsRequired();

        builder
            .HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Navigation(x => x.Lines)
            .AutoInclude();

        builder
            .HasIndex(x => x.Number)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
