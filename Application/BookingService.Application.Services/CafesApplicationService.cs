using AutoMapper;
using BookingService.Application.Models.Cafes;
using BookingService.Application.Services.Abstractions;
using BookingService.Domain.Repositories.Abstractions;

namespace BookingService.Application.Services;

public class CafesApplicationService(ICafeRepository cafeRepository, IMapper mapper) : ICafesApplicationService
{
    public async Task<IEnumerable<CafeModel>> GetCafesAsync(CancellationToken cancellationToken = default)
        => (await cafeRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<CafeModel>);

    public async Task<CafeModel?> GetCafeByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cafe = await cafeRepository.GetByIdAsync(id, cancellationToken);
        return cafe is null ? null : mapper.Map<CafeModel>(cafe);
    }
}
