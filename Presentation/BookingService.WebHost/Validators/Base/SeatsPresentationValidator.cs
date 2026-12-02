using BookingService.ValueObjects.Validators;
using FluentValidation;

namespace BookingService.WebHost.Validators.Base;

public class SeatsPresentationValidator : AbstractValidator<int>
{
    public SeatsPresentationValidator()
    {
        RuleFor(x => x)
            .InclusiveBetween(SeatsValidator.MIN_VALUE, SeatsValidator.MAX_VALUE);
    }
}
