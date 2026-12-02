using BookingService.WebHost.Requests.Reservations;
using BookingService.WebHost.Validators.Base;
using FluentValidation;

namespace BookingService.WebHost.Validators.Reservations;

public class UserActionValidator : AbstractValidator<UserActionRequest>
{
    public UserActionValidator()
    {
        RuleFor(request => request.UserId)
            .SetValidator(new GuidPresentationValidator());
    }
}
