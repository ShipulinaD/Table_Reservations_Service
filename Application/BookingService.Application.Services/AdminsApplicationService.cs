using AutoMapper;
using BookingService.Application.Models.Admins;
using BookingService.Application.Services.Abstractions;
using BookingService.Domain.Repositories.Abstractions;

namespace BookingService.Application.Services;

public class AdminsApplicationService(IAdminRepository adminRepository, IMapper mapper) : IAdminsApplicationService
{
    public async Task<IEnumerable<AdminModel>> GetAdminsAsync(CancellationToken cancellationToken = default)
        => (await adminRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<AdminModel>);

    public async Task<AdminModel?> GetAdminByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var admin = await adminRepository.GetByIdAsync(id, cancellationToken);
        return admin is null ? null : mapper.Map<AdminModel>(admin);
    }
}
