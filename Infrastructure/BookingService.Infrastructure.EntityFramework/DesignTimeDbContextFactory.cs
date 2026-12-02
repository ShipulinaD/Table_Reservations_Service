using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookingService.Infrastructure.EntityFramework;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var dataSource = ApplicationDataSource.Create(
            "Host=localhost;Port=5433;Database=TableReservationServiceDb;Username=postgres;Password=12345;");
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql(dataSource);
        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
