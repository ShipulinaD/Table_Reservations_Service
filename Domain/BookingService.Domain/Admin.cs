using BookingService.Domain.Base;
using BookingService.Domain.Exceptions;
using BookingService.ValueObjects;

namespace BookingService.Domain;

public class Admin : Entity<Guid>
{
    public Name Name { get; private set; } = default!;

    public Phone Phone { get; private set; } = default!;

    public Cafe Cafe { get; } = default!;

    protected Admin()
    {
    }

    public Admin(Cafe cafe, Name name, Phone phone)
        : this(Guid.NewGuid(), cafe, name, phone)
    {
    }

    public Admin(Guid id, Cafe cafe, Name name, Phone phone)
        : base(id)
    {
        Cafe = cafe ?? throw new ArgumentNullValueException(nameof(cafe));
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Phone = phone ?? throw new ArgumentNullValueException(nameof(phone));
    }

    public IReadOnlyCollection<Reservation> ViewReservations(
        IEnumerable<Reservation> reservations,
        ReservationStatus? status = null,
        DateTime? date = null)
    {
        if (reservations == null) throw new ArgumentNullValueException(nameof(reservations));

        return reservations
            .Where(r => r.Table.Cafe == Cafe)
            .Where(r => status == null || r.Status == status)
            .Where(r => date == null || r.TimeRange.StartTime.Date == date.Value.Date)
            .OrderBy(r => r.TimeRange.StartTime)
            .ToList()
            .AsReadOnly();
    }

    public void ConfirmReservation(Reservation reservation)
    {
        if (reservation == null) throw new ArgumentNullValueException(nameof(reservation));

        EnsureOwnCafe(reservation.Table);

        var conflict = reservation.Table.Reservations
            .FirstOrDefault(r => r != reservation && r.OverlapsWith(reservation.TimeRange));
        if (conflict != null)
            throw new TableAlreadyBookedException(reservation.Table, conflict);

        reservation.Confirm(this);
    }

    public void RejectReservation(Reservation reservation)
    {
        if (reservation == null) throw new ArgumentNullValueException(nameof(reservation));

        EnsureOwnCafe(reservation.Table);

        reservation.Reject(this);
    }

    public Table AddTable(int number, Seats seats)
        => Cafe.AddTable(number, seats);

    public bool ChangeTableSeats(Table table, Seats seats)
    {
        if (table == null) throw new ArgumentNullValueException(nameof(table));

        EnsureOwnCafe(table);

        return table.ChangeSeats(seats);
    }

    public void RemoveTable(Table table)
    {
        if (table == null) throw new ArgumentNullValueException(nameof(table));

        EnsureOwnCafe(table);

        Cafe.RemoveTable(table);
    }

    private void EnsureOwnCafe(Table table)
    {
        if (table.Cafe != Cafe)
            throw new AnotherCafeAdminException(table.Cafe, this);
    }
}
