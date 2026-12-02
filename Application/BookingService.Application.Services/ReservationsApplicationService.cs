using AutoMapper;
using BookingService.Application.Models.Reservations;
using BookingService.Application.Services.Abstractions;
using BookingService.Application.Services.Helpers;
using BookingService.Domain.Repositories.Abstractions;
using BookingService.ValueObjects;

namespace BookingService.Application.Services;

public class ReservationsApplicationService(
    IReservationRepository reservationRepository,
    ITableRepository tableRepository,
    IUserRepository userRepository,
    IAdminRepository adminRepository,
    IMapper mapper) : IReservationsApplicationService
{
    public async Task<ReservationModel?> GetReservationByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var reservation = await reservationRepository.GetByIdAsync(id, cancellationToken);
        return reservation is null ? null : mapper.Map<ReservationModel>(reservation);
    }

    public async Task<IEnumerable<ReservationModel>> GetUserReservationsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetRequiredAsync(userId, cancellationToken);
        await reservationRepository.GetReservationsByUserIdAsync(userId, cancellationToken);

        return user.Reservations
            .OrderByDescending(r => r.TimeRange.StartTime)
            .Select(mapper.Map<ReservationModel>)
            .ToList();
    }

    public async Task<IEnumerable<ReservationModel>> GetCafeReservationsAsync(ReservationsFilterModel filter, CancellationToken cancellationToken = default)
    {
        var admin = await adminRepository.GetRequiredAsync(filter.AdminId, cancellationToken);
        var reservations = await reservationRepository.GetReservationsByCafeIdAsync(admin.Cafe.Id, cancellationToken);

        var status = ParseStatus(filter.Status);
        var date = filter.Date?.ToUtc();

        return admin.ViewReservations(reservations, status, date)
            .Select(mapper.Map<ReservationModel>)
            .ToList();
    }

    public async Task<ReservationModel?> CreateReservationAsync(CreateReservationModel reservationInformation, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetRequiredAsync(reservationInformation.UserId, cancellationToken);
        var table = await tableRepository.GetRequiredAsync(reservationInformation.TableId, cancellationToken);

        var reservation = user.CreateReservation(
            table,
            new TimeRange(reservationInformation.StartTime.ToUtc(), reservationInformation.EndTime.ToUtc()),
            new GuestsCount(reservationInformation.GuestsCount));

        var createdReservation = await reservationRepository.AddAsync(reservation, cancellationToken);
        return createdReservation is null ? null : mapper.Map<ReservationModel>(createdReservation);
    }

    public async Task<ReservationModel> CancelReservationAsync(Guid reservationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var reservation = await reservationRepository.GetRequiredAsync(reservationId, cancellationToken);
        var user = await userRepository.GetRequiredAsync(userId, cancellationToken);

        user.CancelReservation(reservation);
        await reservationRepository.UpdateAsync(reservation, cancellationToken);

        return mapper.Map<ReservationModel>(reservation);
    }

    public async Task<ReservationModel> ConfirmReservationAsync(Guid reservationId, Guid adminId, CancellationToken cancellationToken = default)
    {
        var reservation = await reservationRepository.GetRequiredAsync(reservationId, cancellationToken);
        var admin = await adminRepository.GetRequiredAsync(adminId, cancellationToken);

        admin.ConfirmReservation(reservation);
        await reservationRepository.UpdateAsync(reservation, cancellationToken);

        return mapper.Map<ReservationModel>(reservation);
    }

    public async Task<ReservationModel> RejectReservationAsync(Guid reservationId, Guid adminId, CancellationToken cancellationToken = default)
    {
        var reservation = await reservationRepository.GetRequiredAsync(reservationId, cancellationToken);
        var admin = await adminRepository.GetRequiredAsync(adminId, cancellationToken);

        admin.RejectReservation(reservation);
        await reservationRepository.UpdateAsync(reservation, cancellationToken);

        return mapper.Map<ReservationModel>(reservation);
    }

    private static ReservationStatus? ParseStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return null;

        if (Enum.TryParse<ReservationStatus>(status, true, out var parsed) && Enum.IsDefined(parsed))
            return parsed;

        throw new ArgumentException($"Unknown reservation status \"{status}\". Allowed: Pending, Reserved, Cancelled.", nameof(status));
    }
}
