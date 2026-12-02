namespace BookingService.Application.Models.Reservations;

public record class ReservationsFilterModel(Guid AdminId, string? Status, DateTime? Date);
