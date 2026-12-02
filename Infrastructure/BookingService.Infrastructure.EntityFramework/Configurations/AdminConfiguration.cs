using BookingService.Domain;
using BookingService.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingService.Infrastructure.EntityFramework.Configurations
{
    public class AdminConfiguration : IEntityTypeConfiguration<Admin>
    {
        public void Configure(EntityTypeBuilder<Admin> builder)
        {
            builder.ToTable("admins");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").IsRequired().ValueGeneratedNever();

            builder.Property(x => x.Name)
                .HasColumnName("name")
                .IsRequired()
                .HasConversion(name => name.Value, str => new Name(str))
                .HasColumnType("varchar");

            builder.Property(x => x.Phone)
                .HasColumnName("phone")
                .IsRequired()
                .HasConversion(phone => phone.Value, str => new Phone(str))
                .HasColumnType("varchar");

            builder.HasOne(x => x.Cafe)
                .WithMany()
                .HasForeignKey("cafe_id")
                .IsRequired();
        }
    }
}
