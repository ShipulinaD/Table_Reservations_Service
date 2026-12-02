using BookingService.Domain;
using BookingService.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.EntityFramework.RepositoriesEF;

public class EfCafeRepository(ApplicationDbContext context)
    : EfRepository<Cafe, Guid>(context), ICafeRepository
{
    private readonly DbSet<Cafe> _cafes = context.Set<Cafe>();

    public override Task<Cafe?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _cafes
            .Include("_tables._reservations")
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
}
