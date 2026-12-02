using BookingService.Application.Services.Exceptions;
using BookingService.Domain.Base;
using BookingService.Domain.Repositories.Abstractions.Base;

namespace BookingService.Application.Services.Helpers;

internal static class RepositoryExtensions
{
    public static async Task<TEntity> GetRequiredAsync<TEntity>(
        this IRepository<TEntity, Guid> repository, Guid id, CancellationToken cancellationToken)
        where TEntity : Entity<Guid>
        => await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(typeof(TEntity).Name, id);
}
