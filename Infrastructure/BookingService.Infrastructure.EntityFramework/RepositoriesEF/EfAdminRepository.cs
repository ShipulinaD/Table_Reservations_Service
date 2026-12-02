using BookingService.Domain;
using BookingService.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.EntityFramework.RepositoriesEF;

public class EfAdminRepository(ApplicationDbContext context)
    : EfRepository<Admin, Guid>(context), IAdminRepository
{
    private readonly DbSet<Admin> _admins = context.Set<Admin>();

    public override Task<Admin?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _admins
            .Include(a => a.Cafe)
            .Include("Cafe._tables._reservations")
            .AsSplitQuery()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public override async Task<IEnumerable<Admin>> GetAllAsync(CancellationToken cancellationToken, bool asNoTracking = false)
    {
        var query = _admins.Include(a => a.Cafe);
        return await (asNoTracking ? query.AsNoTracking() : query).ToListAsync(cancellationToken);
    }
}
