using BookingService.Application.Models.Base;

namespace BookingService.Application.Models.Reservations;

public record class CreateReservationModel(
    Guid UserId,
    Guid TableId,
    DateTime StartTime,
    DateTime EndTime,
    int GuestsCount) : ICreateModel;
