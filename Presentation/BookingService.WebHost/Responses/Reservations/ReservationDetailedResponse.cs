namespace BookingService.WebHost.Responses.Reservations;

public record class ReservationDetailedResponse(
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
    Guid? ProcessedByAdminId);
