using AutoMapper;
using BookingService.Application.Models.Users;
using BookingService.Application.Services.Abstractions;
using BookingService.Domain.Repositories.Abstractions;

namespace BookingService.Application.Services;

public class UsersApplicationService(IUserRepository userRepository, IMapper mapper) : IUsersApplicationService
{
    public async Task<IEnumerable<UserModel>> GetUsersAsync(CancellationToken cancellationToken = default)
        => (await userRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<UserModel>);

    public async Task<UserModel?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : mapper.Map<UserModel>(user);
    }
}
