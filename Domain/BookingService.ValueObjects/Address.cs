using BookingService.ValueObjects.Base;
using BookingService.ValueObjects.Validators;

namespace BookingService.ValueObjects;

public class Address(string address) : ValueObject<string>(new AddressValidator(), address);
