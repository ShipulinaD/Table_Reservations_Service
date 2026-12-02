using BookingService.WebHost.Requests.Reservations;
using BookingService.WebHost.Validators.Base;
using FluentValidation;

namespace BookingService.WebHost.Validators.Reservations;

public class AdminActionValidator : AbstractValidator<AdminActionRequest>
{
    public AdminActionValidator()
    {
        RuleFor(request => request.AdminId)
            .SetValidator(new GuidPresentationValidator());
    }
}
