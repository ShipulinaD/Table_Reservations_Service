using BookingService.ValueObjects.Base;
using BookingService.ValueObjects.Exceptions;

namespace BookingService.ValueObjects.Validators;

public class GuestsCountValidator : IValidator<int>
{
    public static int MAX_VALUE => 50;

    public static int MIN_VALUE => 1;

    public void Validate(int value)
    {
        if (value < MIN_VALUE || value > MAX_VALUE)
            throw new ArgumentOutOfRangeIntException(nameof(value), value, MIN_VALUE, MAX_VALUE);
    }
}