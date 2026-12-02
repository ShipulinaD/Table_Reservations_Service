namespace BookingService.Domain.Exceptions;

public class TableNumberAlreadyExistsException(Cafe cafe, int number)
    : InvalidOperationException($"The cafe {cafe.Name} already has a table with number {number} (cafe id = {cafe.Id}).")
{
    public Cafe Cafe => cafe;
    public int Number => number;
}
