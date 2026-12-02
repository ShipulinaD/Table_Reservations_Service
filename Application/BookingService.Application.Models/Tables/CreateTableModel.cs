using BookingService.Application.Models.Base;

namespace BookingService.Application.Models.Tables;

public record class CreateTableModel(Guid AdminId, int Number, int Seats) : ICreateModel;
