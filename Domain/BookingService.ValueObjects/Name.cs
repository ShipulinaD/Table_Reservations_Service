using BookingService.ValueObjects.Base;
using BookingService.ValueObjects.Validators;

namespace BookingService.ValueObjects;

public class Name(string name) : ValueObject<string>(new NameValidator(), name);
