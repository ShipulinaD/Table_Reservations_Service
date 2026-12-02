namespace BookingService.WebHost.Requests.Reservations;

public record class CreateReservationRequest(Guid UserId, Guid TableId, DateTime StartTime, DateTime EndTime, int GuestsCount);
