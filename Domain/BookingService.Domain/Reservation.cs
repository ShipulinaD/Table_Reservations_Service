using BookingService.Domain.Base;
using BookingService.Domain.Exceptions;
using BookingService.ValueObjects;

namespace BookingService.Domain;

public class Reservation : Entity<Guid>
{
    public User User { get; } = default!;

    public Table Table { get; } = default!;

    public TimeRange TimeRange { get; } = default!;

    public GuestsCount GuestsCount { get; } = default!;

    public ReservationStatus Status { get; private set; }

    public Admin? ConfirmedBy { get; private set; }

    protected Reservation()
    {
    }

    internal Reservation(User user, Table table, TimeRange timeRange, GuestsCount guestsCount)
        : this(Guid.NewGuid(), user, table, timeRange, guestsCount, ReservationStatus.Pending)
    {
    }

    protected Reservation(
        Guid id,
        User user,
        Table table,
        TimeRange timeRange,
        GuestsCount guestsCount,
        ReservationStatus status)
        : base(id)
    {
        User = user ?? throw new ArgumentNullValueException(nameof(user));
        Table = table ?? throw new ArgumentNullValueException(nameof(table));
        TimeRange = timeRange ?? throw new ArgumentNullValueException(nameof(timeRange));
        GuestsCount = guestsCount ?? throw new ArgumentNullValueException(nameof(guestsCount));

        if (guestsCount.Value > table.Seats.Value)
            throw new GuestsExceedSeatsException(table, guestsCount.Value);

        Status = status;
    }

    public bool IsActive() => Status != ReservationStatus.Cancelled;

    public bool OverlapsWith(TimeRange other)
        => other != null && IsActive() && TimeRange.Overlaps(other);

    internal void Confirm(Admin admin)
    {
        if (Status != ReservationStatus.Pending)
            throw new InvalidReservationStatusException(this, ReservationStatus.Reserved);

        Status = ReservationStatus.Reserved;
        ConfirmedBy = admin;
    }

    internal void Reject(Admin admin)
    {
        if (Status != ReservationStatus.Pending)
            throw new InvalidReservationStatusException(this, ReservationStatus.Cancelled);

        Status = ReservationStatus.Cancelled;
        ConfirmedBy = admin;
    }

    internal void Cancel()
    {
        if (Status == ReservationStatus.Cancelled)
            throw new InvalidReservationStatusException(this, ReservationStatus.Cancelled);

        if (TimeRange.StartTime <= DateTime.UtcNow)
            throw new CancelPastReservationException(this);

        Status = ReservationStatus.Cancelled;
    }
}
