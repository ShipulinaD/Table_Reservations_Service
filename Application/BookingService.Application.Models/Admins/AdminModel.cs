using BookingService.Application.Models.Base;

namespace BookingService.Application.Models.Admins;

public record class AdminModel(Guid Id, string Name, string Phone, Guid CafeId, string CafeName) : IModel<Guid>;
