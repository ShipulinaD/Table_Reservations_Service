namespace BookingService.WebHost.Responses.Users;

public record class UserDetailedResponse(Guid Id, string Name, string Phone);
