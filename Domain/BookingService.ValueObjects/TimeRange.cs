using BookingService.ValueObjects.Base;
using BookingService.ValueObjects.Validators;

namespace BookingService.ValueObjects;

public class TimeRange(DateTime startTime, DateTime endTime)
    : ValueObject<(DateTime StartTime, DateTime EndTime)>(new TimeRangeValidator(), (startTime, endTime))
{
    public DateTime StartTime => Value.StartTime;
    public DateTime EndTime => Value.EndTime;

    public bool Overlaps(TimeRange other)
    {
        if (other == null) return false;
        return StartTime < other.EndTime && other.StartTime < EndTime;
    }
}

