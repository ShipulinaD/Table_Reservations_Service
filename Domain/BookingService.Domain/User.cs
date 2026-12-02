using BookingService.Domain.Base;
using BookingService.Domain.Exceptions;
using BookingService.ValueObjects;

namespace BookingService.Domain;

public class User : Entity<Guid>
{
    private readonly ICollection<Reservation> _reservations = [];

    public Name Name { get; private set; } = default!;

    public Phone Phone { get; private set; } = default!;

    public IReadOnlyCollection<Reservation> Reservations => _reservations.ToList().AsReadOnly();

    protected User()
    {
    }

    public User(Name name, Phone phone)
        : this(Guid.NewGuid(), name, phone)
    {
    }

    public User(Guid id, Name name, Phone phone)
        : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Phone = phone ?? throw new ArgumentNullValueException(nameof(phone));
    }

    public IReadOnlyCollection<Table> ViewAvailableTables(Cafe cafe, TimeRange timeRange, GuestsCount guestsCount)
    {
        if (cafe == null) throw new ArgumentNullValueException(nameof(cafe));
        if (timeRange == null) throw new ArgumentNullValueException(nameof(timeRange));
        if (guestsCount == null) throw new ArgumentNullValueException(nameof(guestsCount));

        EnsureInFuture(timeRange);

        return cafe.GetAvailableTables(timeRange, guestsCount);
    }

    public Reservation CreateReservation(Table table, TimeRange timeRange, GuestsCount guestsCount)
    {
        if (table == null) throw new ArgumentNullValueException(nameof(table));
        if (timeRange == null) throw new ArgumentNullValueException(nameof(timeRange));
        if (guestsCount == null) throw new ArgumentNullValueException(nameof(guestsCount));

        EnsureInFuture(timeRange);

        var reservation = new Reservation(this, table, timeRange, guestsCount);
        table.AddReservation(reservation);
        _reservations.Add(reservation);
        return reservation;
    }

    public void CancelReservation(Reservation reservation)
    {
        if (reservation == null) throw new ArgumentNullValueException(nameof(reservation));

        if (reservation.User != this)
            throw new AnotherUserCancelReservationException(reservation, this);

        reservation.Cancel();
    }

    private static void EnsureInFuture(TimeRange timeRange)
    {
        if (timeRange.StartTime <= DateTime.UtcNow)
            throw new ReservationInPastException(timeRange);
    }
}
