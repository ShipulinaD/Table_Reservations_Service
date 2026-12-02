using BookingService.Application.Models.Base;

namespace BookingService.Application.Models.Users;

public record class UserModel(Guid Id, string Name, string Phone) : IModel<Guid>;
