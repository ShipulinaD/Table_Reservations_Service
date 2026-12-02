using BookingService.ValueObjects;

namespace BookingService.Domain.Exceptions;

public class ReservationInPastException(TimeRange timeRange)
    : ArgumentException($"The reservation time from {timeRange.StartTime:u} to {timeRange.EndTime:u} must be in the future.")
{
    public TimeRange TimeRange => timeRange;
}
