using BookingService.Domain;
using BookingService.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.EntityFramework.RepositoriesEF;

public class EfUserRepository(ApplicationDbContext context)
    : EfRepository<User, Guid>(context), IUserRepository
{
    private readonly DbSet<User> _users = context.Set<User>();

    public override Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _users
            .Include("_reservations")
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
}
