namespace BookingService.WebHost.Requests.Tables;

public record class UpdateTableRequest(Guid AdminId, int Seats);
