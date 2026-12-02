using BookingService.Domain;
using BookingService.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.EntityFramework.RepositoriesEF;

public class EfReservationRepository(ApplicationDbContext context)
    : EfRepository<Reservation, Guid>(context), IReservationRepository
{
    private readonly DbSet<Reservation> _reservations = context.Set<Reservation>();

    public override Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _reservations
            .Include(r => r.User)
            .Include(r => r.ConfirmedBy)
            .Include(r => r.Table).ThenInclude(t => t.Cafe)
            .Include("Table._reservations")
            .AsSplitQuery()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IEnumerable<Reservation>> GetReservationsByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        => await WithDetails()
            .Where(r => r.User.Id == userId)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Reservation>> GetReservationsByCafeIdAsync(Guid cafeId, CancellationToken cancellationToken)
        => await WithDetails()
            .Where(r => r.Table.Cafe.Id == cafeId)
            .ToListAsync(cancellationToken);

    private IQueryable<Reservation> WithDetails()
        => _reservations
            .Include(r => r.User)
            .Include(r => r.ConfirmedBy)
            .Include(r => r.Table).ThenInclude(t => t.Cafe);
}
