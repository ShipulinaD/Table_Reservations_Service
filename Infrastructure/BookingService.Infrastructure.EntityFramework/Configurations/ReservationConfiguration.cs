using BookingService.Domain;
using BookingService.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingService.Infrastructure.EntityFramework.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("reservations");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").IsRequired().ValueGeneratedNever();

            builder.OwnsOne(x => x.TimeRange, tr =>
            {
                tr.Property(p => p.StartTime)
                    .HasColumnName("start_time")
                    .IsRequired()
                    .HasConversion(
                        src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                        dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc));

                tr.Property(p => p.EndTime)
                    .HasColumnName("end_time")
                    .IsRequired()
                    .HasConversion(
                        src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                        dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc));
            });

            builder.Property(x => x.GuestsCount)
                .HasColumnName("guests_count")
                .IsRequired()
                .HasConversion(count => count.Value, val => new GuestsCount(val));

            builder.Property(x => x.Status)
                .HasColumnName("status")
                .IsRequired();

            builder.HasOne(x => x.ConfirmedBy)
                .WithMany()
                .HasForeignKey("confirmed_by")
                .IsRequired(false);
        }
    }
}
