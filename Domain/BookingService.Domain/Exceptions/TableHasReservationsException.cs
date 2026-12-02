namespace BookingService.Domain.Exceptions;

public class TableHasReservationsException(Table table)
    : InvalidOperationException($"The table {table.Number} can't be removed because it has upcoming reservations (table id = {table.Id}).")
{
    public Table Table => table;
}
