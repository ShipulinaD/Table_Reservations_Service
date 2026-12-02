using BookingService.Application.Models.Base;

namespace BookingService.Application.Models.Cafes;

public record class CafeModel(Guid Id, string Name, string Address) : IModel<Guid>;
