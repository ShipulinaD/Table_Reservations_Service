namespace BookingService.WebHost.Responses.Tables;

public record class TableResponse(Guid Id, Guid CafeId, int Number, int Seats);
