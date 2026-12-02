namespace BookingService.Application.Models.Tables;

public record class FindTablesModel(Guid UserId, Guid CafeId, DateTime StartTime, DateTime EndTime, int GuestsCount);
