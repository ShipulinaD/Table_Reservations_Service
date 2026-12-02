using BookingService.Domain;
using BookingService.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingService.Infrastructure.EntityFramework.Configurations
{
    public class TableConfiguration : IEntityTypeConfiguration<Table>
    {
        public void Configure(EntityTypeBuilder<Table> builder)
        {
            builder.ToTable("tables");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").IsRequired().ValueGeneratedNever();

            builder.Property(x => x.Number)
                .HasColumnName("number")
                .IsRequired();

            builder.Property(x => x.Seats)
                .HasColumnName("seats")
                .IsRequired()
                .HasConversion(seats => seats.Value, val => new Seats(val));

            builder.HasOne(x => x.Cafe).WithMany("_tables");

            builder.HasMany<Reservation>("_reservations")
                .WithOne(x => x.Table)
                .HasForeignKey("table_id")
                .HasPrincipalKey(x => x.Id);

            builder.Ignore(x => x.Reservations);
        }
    }
}
