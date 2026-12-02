using BookingService.Domain.Repositories.Abstractions;
using BookingService.Infrastructure.EntityFramework;
using BookingService.Infrastructure.EntityFramework.RepositoriesEF;
using BookingService.WebHost.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace BookingService.WebHost;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string for ApplicationDbContext is not configured.");
        }

        var dataSource = ApplicationDataSource.Create(connectionString);
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(dataSource, npgsql =>
            {
                npgsql.MigrationsAssembly("BookingService.Infrastructure.EntityFramework");
            });
        });

        builder.Services.AddScoped<IUserRepository, EfUserRepository>();
        builder.Services.AddScoped<ICafeRepository, EfCafeRepository>();
        builder.Services.AddScoped<IAdminRepository, EfAdminRepository>();
        builder.Services.AddScoped<ITableRepository, EfTableRepository>();
        builder.Services.AddScoped<IReservationRepository, EfReservationRepository>();

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "Booking service API",
                Description = "API бронирования столиков в кафе."
            });
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseAuthorization();
        app.MapControllers();

        app.MigrateDatabase<ApplicationDbContext>()
           .SeedDatabase();

        app.Run();
    }
}
