using BookingService.Domain;
using BookingService.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingService.Infrastructure.EntityFramework.Configurations
{
    public class CafeConfiguration : IEntityTypeConfiguration<Cafe>
    {
        public void Configure(EntityTypeBuilder<Cafe> builder)
        {
            builder.ToTable("cafes");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").IsRequired().ValueGeneratedNever();

            builder.Property(x => x.Name)
                .HasColumnName("name")
                .IsRequired()
                .HasConversion(name => name.Value, str => new Name(str))
                .HasColumnType("varchar");

            builder.Property(x => x.Address)
                .HasColumnName("address")
                .IsRequired()
                .HasConversion(addr => addr.Value, str => new Address(str))
                .HasColumnType("varchar");

            builder.HasMany<Table>("_tables")
                .WithOne(x => x.Cafe)
                .HasForeignKey("cafe_id")
                .HasPrincipalKey(x => x.Id);

            builder.Ignore(x => x.Tables);
        }
    }
}
