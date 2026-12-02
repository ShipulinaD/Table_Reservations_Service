using BookingService.Domain;
using BookingService.ValueObjects;

namespace BookingService.Infrastructure.EntityFramework.Seeding;

public static class ApplicationDbContextSeed
{
    public static readonly Guid FirstCafeId = Guid.Parse("b0000000-0000-0000-0000-000000000001");
    public static readonly Guid SecondCafeId = Guid.Parse("b0000000-0000-0000-0000-000000000002");
    public static readonly Guid FirstAdminId = Guid.Parse("a0000000-0000-0000-0000-000000000001");
    public static readonly Guid SecondAdminId = Guid.Parse("a0000000-0000-0000-0000-000000000002");
    public static readonly Guid FirstUserId = Guid.Parse("c0000000-0000-0000-0000-000000000001");
    public static readonly Guid SecondUserId = Guid.Parse("c0000000-0000-0000-0000-000000000002");

    public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Cafes.FindAsync(new object[] { FirstCafeId }, cancellationToken) is null)
        {
            var cafe = new Cafe(FirstCafeId, new Name("NutsCafe"), new Address("ул. Ленина, 10"));
            var admin = new Admin(FirstAdminId, cafe, new Name("Анна Петрова"), new Phone("+79991112233"));
            admin.AddTable(1, new Seats(2));
            admin.AddTable(2, new Seats(4));
            admin.AddTable(3, new Seats(6));
            context.Cafes.Add(cafe);
            context.Admins.Add(admin);
        }

        if (await context.Cafes.FindAsync(new object[] { SecondCafeId }, cancellationToken) is null)
        {
            var cafe = new Cafe(SecondCafeId, new Name("Кофейня на Мира"), new Address("пр. Мира, 25"));
            var admin = new Admin(SecondAdminId, cafe, new Name("Пётр Сидоров"), new Phone("+79990001122"));
            admin.AddTable(1, new Seats(2));
            admin.AddTable(2, new Seats(4));
            context.Cafes.Add(cafe);
            context.Admins.Add(admin);
        }

        if (await context.Users.FindAsync(new object[] { FirstUserId }, cancellationToken) is null)
            context.Users.Add(new User(FirstUserId, new Name("Иван Иванов"), new Phone("+79994445566")));

        if (await context.Users.FindAsync(new object[] { SecondUserId }, cancellationToken) is null)
            context.Users.Add(new User(SecondUserId, new Name("Мария Смирнова"), new Phone("+79993332211")));

        if (context.ChangeTracker.HasChanges())
            await context.SaveChangesAsync(cancellationToken);
    }
}
