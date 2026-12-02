namespace BookingService.WebHost.Responses.Reservations;

public record class ReservationShortResponse(Guid Id, string CafeName, int TableNumber, DateTime StartTime, DateTime EndTime, string Status);
