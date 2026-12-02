using BookingService.Domain.Repositories.Abstractions.Base;

namespace BookingService.Domain.Repositories.Abstractions;

public interface IReservationRepository : IRepository<Reservation, Guid>
{
    Task<IEnumerable<Reservation>> GetReservationsByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<IEnumerable<Reservation>> GetReservationsByCafeIdAsync(Guid cafeId, CancellationToken cancellationToken);
}
