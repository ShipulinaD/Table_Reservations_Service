using BookingService.ValueObjects.Base;
using BookingService.ValueObjects.Validators;

namespace BookingService.ValueObjects;

public class GuestsCount(int count) : ValueObject<int>(new GuestsCountValidator(), count);
