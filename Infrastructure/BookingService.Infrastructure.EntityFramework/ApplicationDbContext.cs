using BookingService.Domain;
using BookingService.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.EntityFramework;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Cafe> Cafes { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Table> Tables { get; set; }
    public DbSet<Reservation> Reservations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresEnum<ReservationStatus>();
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
}
