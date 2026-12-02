namespace BookingService.Application.Models.Tables;

public record class UpdateTableModel(Guid Id, Guid AdminId, int Seats);
