namespace BookingService.Domain.Exceptions;

public class TableSeatsConflictException(Table table, Reservation reservation)
    : InvalidOperationException($"The seats of the table {table.Number} can't be reduced: there is a reservation for {reservation.GuestsCount.Value} guests (reservation id = {reservation.Id}).")
{
    public Table Table => table;
    public Reservation Reservation => reservation;
}
