using BookingService.Domain;
using BookingService.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.EntityFramework.RepositoriesEF;

public class EfTableRepository(ApplicationDbContext context)
    : EfRepository<Table, Guid>(context), ITableRepository
{
    private readonly DbSet<Table> _tables = context.Set<Table>();

    public override Task<Table?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _tables
            .Include(t => t.Cafe)
            .Include("_reservations")
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<IEnumerable<Table>> GetTablesByCafeIdAsync(Guid cafeId, CancellationToken cancellationToken)
        => await _tables
            .Include(t => t.Cafe)
            .Where(t => t.Cafe.Id == cafeId)
            .OrderBy(t => t.Number)
            .ToListAsync(cancellationToken);
}
