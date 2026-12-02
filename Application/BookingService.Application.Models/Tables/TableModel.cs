using BookingService.Application.Models.Base;

namespace BookingService.Application.Models.Tables;

public record class TableModel(Guid Id, Guid CafeId, int Number, int Seats) : IModel<Guid>;
