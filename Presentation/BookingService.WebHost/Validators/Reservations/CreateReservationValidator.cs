using BookingService.ValueObjects.Validators;
using BookingService.WebHost.Requests.Reservations;
using BookingService.WebHost.Validators.Base;
using FluentValidation;

namespace BookingService.WebHost.Validators.Reservations;

public class CreateReservationValidator : AbstractValidator<CreateReservationRequest>
{
    public CreateReservationValidator()
    {
        RuleFor(request => request.UserId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(request => request.TableId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(request => request.GuestsCount)
            .SetValidator(new GuestsCountPresentationValidator());

        RuleFor(request => request.StartTime)
            .NotEmpty();

        RuleFor(request => request.EndTime)
            .GreaterThan(request => request.StartTime)
            .WithMessage("End time must be later than start time.");

        RuleFor(request => request)
            .Must(request => request.EndTime - request.StartTime <= TimeSpan.FromHours(TimeRangeValidator.MAX_DURATION_HOURS))
            .WithName("EndTime")
            .WithMessage($"Reservation must not be longer than {TimeRangeValidator.MAX_DURATION_HOURS} hours.");
    }
}
