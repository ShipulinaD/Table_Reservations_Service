using BookingService.Application.Models.Reservations;

namespace BookingService.Application.Services.Abstractions;

public interface IReservationsApplicationService
{
    Task<ReservationModel?> GetReservationByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IEnumerable<ReservationModel>> GetUserReservationsAsync(Guid userId, CancellationToken cancellationToken);

    Task<IEnumerable<ReservationModel>> GetCafeReservationsAsync(ReservationsFilterModel filter, CancellationToken cancellationToken);

    Task<ReservationModel?> CreateReservationAsync(CreateReservationModel reservationInformation, CancellationToken cancellationToken);

    Task<ReservationModel> CancelReservationAsync(Guid reservationId, Guid userId, CancellationToken cancellationToken);

    Task<ReservationModel> ConfirmReservationAsync(Guid reservationId, Guid adminId, CancellationToken cancellationToken);

    Task<ReservationModel> RejectReservationAsync(Guid reservationId, Guid adminId, CancellationToken cancellationToken);
}
