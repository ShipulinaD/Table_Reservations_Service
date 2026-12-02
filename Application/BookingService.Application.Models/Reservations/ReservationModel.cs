using BookingService.Application.Models.Base;

namespace BookingService.Application.Models.Reservations;

public record class ReservationModel(
    Guid Id,
    Guid UserId,
    string UserName,
    Guid CafeId,
    string CafeName,
    Guid TableId,
    int TableNumber,
    DateTime StartTime,
    DateTime EndTime,
    int GuestsCount,
    string Status,
    Guid? ProcessedByAdminId) : IModel<Guid>;
