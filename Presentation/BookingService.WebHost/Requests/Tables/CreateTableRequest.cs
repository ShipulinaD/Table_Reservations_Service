namespace BookingService.WebHost.Requests.Tables;

public record class CreateTableRequest(Guid AdminId, int Number, int Seats);
