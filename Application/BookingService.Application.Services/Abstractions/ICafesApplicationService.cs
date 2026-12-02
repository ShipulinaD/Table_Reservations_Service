using BookingService.Application.Models.Cafes;

namespace BookingService.Application.Services.Abstractions;

public interface ICafesApplicationService
{
    Task<IEnumerable<CafeModel>> GetCafesAsync(CancellationToken cancellationToken);

    Task<CafeModel?> GetCafeByIdAsync(Guid id, CancellationToken cancellationToken);
}
