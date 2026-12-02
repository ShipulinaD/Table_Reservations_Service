using BookingService.ValueObjects.Base;
using BookingService.ValueObjects.Exceptions;

namespace BookingService.ValueObjects.Validators;

public class TimeRangeValidator : IValidator<(DateTime StartTime, DateTime EndTime)>
{
    public static int MAX_DURATION_HOURS => 3;

    public static int MIN_DURATION_MINUTES => 30;

    public void Validate((DateTime StartTime, DateTime EndTime) value)
    {
        if (value.StartTime >= value.EndTime)
            throw new InvalidTimeRangeException(value.StartTime, value.EndTime,
                "Start time must be less than end time.");

        var duration = value.EndTime - value.StartTime;

        if (duration.TotalMinutes < MIN_DURATION_MINUTES)
            throw new InvalidTimeRangeException(value.StartTime, value.EndTime,
                $"Reservation must be at least {MIN_DURATION_MINUTES} minutes long.");

        if (duration.TotalHours > MAX_DURATION_HOURS)
            throw new InvalidTimeRangeException(value.StartTime, value.EndTime,
                $"Reservation must not be longer than {MAX_DURATION_HOURS} hours.");
    }
}