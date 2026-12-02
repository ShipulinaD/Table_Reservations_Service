using BookingService.Application.Models.Admins;

namespace BookingService.Application.Services.Abstractions;

public interface IAdminsApplicationService
{
    Task<IEnumerable<AdminModel>> GetAdminsAsync(CancellationToken cancellationToken);

    Task<AdminModel?> GetAdminByIdAsync(Guid id, CancellationToken cancellationToken);
}
