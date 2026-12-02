using BookingService.Domain.Base;
using BookingService.Domain.Exceptions;
using BookingService.ValueObjects;

namespace BookingService.Domain;

public class Table : Entity<Guid>
{
    private readonly ICollection<Reservation> _reservations = [];

    public int Number { get; private set; }

    public Seats Seats { get; private set; } = default!;

    public Cafe Cafe { get; } = default!;

    public IReadOnlyCollection<Reservation> Reservations => _reservations.ToList().AsReadOnly();

    protected Table()
    {
    }

    internal Table(Cafe cafe, int number, Seats seats)
        : this(Guid.NewGuid(), cafe, number, seats)
    {
    }

    protected Table(Guid id, Cafe cafe, int number, Seats seats)
        : base(id)
    {
        Cafe = cafe ?? throw new ArgumentNullValueException(nameof(cafe));
        Seats = seats ?? throw new ArgumentNullValueException(nameof(seats));

        if (number < 1)
            throw new ArgumentOutOfRangeException(nameof(number), number, "Table number must be positive.");

        Number = number;
    }

    internal bool IsFree(TimeRange timeRange)
        => !_reservations.Any(r => r.OverlapsWith(timeRange));

    internal bool HasUpcomingReservations()
        => _reservations.Any(r => r.IsActive() && r.TimeRange.EndTime > DateTime.UtcNow);

    internal void AddReservation(Reservation reservation)
    {
        if (reservation == null) throw new ArgumentNullValueException(nameof(reservation));

        var conflict = _reservations.FirstOrDefault(r => r.OverlapsWith(reservation.TimeRange));
        if (conflict != null)
            throw new TableAlreadyBookedException(this, conflict);

        _reservations.Add(reservation);
    }

    internal bool ChangeSeats(Seats newSeats)
    {
        if (newSeats == null) throw new ArgumentNullValueException(nameof(newSeats));

        if (Seats == newSeats) return false;

        var tooBig = _reservations.FirstOrDefault(r =>
            r.IsActive()
            && r.TimeRange.EndTime > DateTime.UtcNow
            && r.GuestsCount.Value > newSeats.Value);
        if (tooBig != null)
            throw new TableSeatsConflictException(this, tooBig);

        Seats = newSeats;
        return true;
    }
}
