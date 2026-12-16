namespace NovaCore.Inventory.Persistence.Configs;

public sealed class ReservationConfig : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("reservations");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Reference)
            .HasMaxLength(Reservation.MaxReferenceLength)
            .IsRequired();

        builder
            .Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder
            .Property(x => x.Reason)
            .HasMaxLength(Reservation.MaxReasonLength)
            .IsRequired();

        builder
            .HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Navigation(x => x.Lines)
            .AutoInclude();

        builder
            .HasIndex(x => x.Reference)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
