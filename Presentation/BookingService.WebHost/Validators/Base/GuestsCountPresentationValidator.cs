using BookingService.ValueObjects.Validators;
using FluentValidation;

namespace BookingService.WebHost.Validators.Base;

public class GuestsCountPresentationValidator : AbstractValidator<int>
{
    public GuestsCountPresentationValidator()
    {
        RuleFor(x => x)
            .InclusiveBetween(GuestsCountValidator.MIN_VALUE, GuestsCountValidator.MAX_VALUE);
    }
}
