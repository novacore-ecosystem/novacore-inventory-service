namespace NovaCore.Inventory.Persistence.Configs;

public sealed class StockCountConfig : IEntityTypeConfiguration<StockCount>
{
    public void Configure(EntityTypeBuilder<StockCount> builder)
    {
        builder.ToTable("stock_counts");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Number)
            .HasMaxLength(StockCount.MaxNumberLength)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Note)
            .HasMaxLength(StockCount.MaxNoteLength)
            .IsRequired();

        builder
            .HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.CountId)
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
