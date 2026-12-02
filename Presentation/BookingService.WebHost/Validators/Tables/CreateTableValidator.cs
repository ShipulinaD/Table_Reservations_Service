using BookingService.WebHost.Requests.Tables;
using BookingService.WebHost.Validators.Base;
using FluentValidation;

namespace BookingService.WebHost.Validators.Tables;

public class CreateTableValidator : AbstractValidator<CreateTableRequest>
{
    public CreateTableValidator()
    {
        RuleFor(request => request.AdminId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(request => request.Number)
            .GreaterThan(0);

        RuleFor(request => request.Seats)
            .SetValidator(new SeatsPresentationValidator());
    }
}
