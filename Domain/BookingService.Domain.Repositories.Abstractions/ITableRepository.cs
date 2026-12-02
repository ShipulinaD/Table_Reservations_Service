using BookingService.Domain.Repositories.Abstractions.Base;

namespace BookingService.Domain.Repositories.Abstractions;

public interface ITableRepository : IRepository<Table, Guid>
{
    Task<IEnumerable<Table>> GetTablesByCafeIdAsync(Guid cafeId, CancellationToken cancellationToken);
}
