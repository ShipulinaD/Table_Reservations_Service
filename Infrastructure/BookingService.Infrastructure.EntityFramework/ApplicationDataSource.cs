using BookingService.ValueObjects;
using Npgsql;

namespace BookingService.Infrastructure.EntityFramework;

public static class ApplicationDataSource
{
    public static NpgsqlDataSource Create(string connectionString)
    {
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.MapEnum<ReservationStatus>();
        return dataSourceBuilder.Build();
    }
}
