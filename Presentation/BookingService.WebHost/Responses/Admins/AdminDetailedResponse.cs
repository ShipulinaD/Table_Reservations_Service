namespace BookingService.WebHost.Responses.Admins;

public record class AdminDetailedResponse(Guid Id, string Name, string Phone, Guid CafeId, string CafeName);
