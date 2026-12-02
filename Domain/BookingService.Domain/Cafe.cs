using BookingService.Domain.Base;
using BookingService.Domain.Exceptions;
using BookingService.ValueObjects;

namespace BookingService.Domain;

public class Cafe : Entity<Guid>
{
    private readonly ICollection<Table> _tables = [];

    public Name Name { get; private set; } = default!;

    public Address Address { get; private set; } = default!;

    public IReadOnlyCollection<Table> Tables => _tables.ToList().AsReadOnly();

    protected Cafe()
    {
    }

    public Cafe(Name name, Address address)
        : this(Guid.NewGuid(), name, address)
    {
    }

    public Cafe(Guid id, Name name, Address address)
        : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Address = address ?? throw new ArgumentNullValueException(nameof(address));
    }

    internal IReadOnlyCollection<Table> GetAvailableTables(TimeRange timeRange, GuestsCount guestsCount)
        => _tables
            .Where(t => t.Seats.Value >= guestsCount.Value && t.IsFree(timeRange))
            .OrderBy(t => t.Number)
            .ToList()
            .AsReadOnly();

    internal Table AddTable(int number, Seats seats)
    {
        if (seats == null) throw new ArgumentNullValueException(nameof(seats));

        if (_tables.Any(t => t.Number == number))
            throw new TableNumberAlreadyExistsException(this, number);

        var table = new Table(this, number, seats);
        _tables.Add(table);
        return table;
    }

    internal void RemoveTable(Table table)
    {
        if (table == null) throw new ArgumentNullValueException(nameof(table));

        if (!_tables.Contains(table))
            throw new TableNotBelongCafeException(this, table);

        if (table.HasUpcomingReservations())
            throw new TableHasReservationsException(table);

        _tables.Remove(table);
    }
}
