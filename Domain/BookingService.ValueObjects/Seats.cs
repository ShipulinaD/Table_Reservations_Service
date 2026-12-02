using BookingService.ValueObjects.Base;
using BookingService.ValueObjects.Validators;

namespace BookingService.ValueObjects;

public class Seats(int seats) : ValueObject<int>(new SeatsValidator(), seats);
