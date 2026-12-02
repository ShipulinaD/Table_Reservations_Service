using BookingService.Domain.Repositories.Abstractions.Base;

namespace BookingService.Domain.Repositories.Abstractions;

public interface ICafeRepository : IRepository<Cafe, Guid>;
