using BookingService.Domain.Repositories.Abstractions.Base;

namespace BookingService.Domain.Repositories.Abstractions;

public interface IAdminRepository : IRepository<Admin, Guid>;
