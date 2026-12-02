using BookingService.ValueObjects.Base;
using BookingService.ValueObjects.Validators;

namespace BookingService.ValueObjects;

public class Phone(string phone) : ValueObject<string>(new PhoneValidator(), phone);
