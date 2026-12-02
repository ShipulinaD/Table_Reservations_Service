using BookingService.WebHost.Requests.Tables;
using BookingService.WebHost.Validators.Base;
using FluentValidation;

namespace BookingService.WebHost.Validators.Tables;

public class UpdateTableValidator : AbstractValidator<UpdateTableRequest>
{
    public UpdateTableValidator()
    {
        RuleFor(request => request.AdminId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(request => request.Seats)
            .SetValidator(new SeatsPresentationValidator());
    }
}
