using System.Text.RegularExpressions;
using BookingService.ValueObjects.Base;
using BookingService.ValueObjects.Exceptions;

namespace BookingService.ValueObjects.Validators;

public class PhoneValidator : IValidator<string>
{
    public static int MAX_DIGITS => 15;

    public static int MIN_DIGITS => 10;

    private static readonly Regex PhoneFormatRegex = new(
        @"^\+?[\d\s\-\(\)]+$",
        RegexOptions.Compiled);

    private static readonly Regex DigitsOnlyRegex = new(
        @"\D",
        RegexOptions.Compiled);

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException(nameof(value));

        if (!PhoneFormatRegex.IsMatch(value))
            throw new InvalidPhoneFormatException(nameof(value), value);

        var digitsOnly = DigitsOnlyRegex.Replace(value, string.Empty);

        if (digitsOnly.Length < MIN_DIGITS || digitsOnly.Length > MAX_DIGITS)
            throw new InvalidPhoneFormatException(nameof(value), value);
    }
}