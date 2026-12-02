using BookingService.Domain;
using BookingService.ValueObjects;

namespace DomainApp;

internal class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Демонстрация доменной логики BookingService ===\n");

        Console.WriteLine("[1] Создаём кафе, администратора, столики и пользователей");
        var cafe = new Cafe(new Name("NutsCafe"), new Address("ул. Ленина, 10"));
        var admin = new Admin(cafe, new Name("Анна Петрова"), new Phone("+79991112233"));
        var table1 = admin.AddTable(1, new Seats(4));
        var table2 = admin.AddTable(2, new Seats(2));
        var user = new User(new Name("Иван Иванов"), new Phone("+79994445566"));
        var user2 = new User(new Name("Мария Смирнова"), new Phone("+79993332211"));
        Console.WriteLine($"  Кафе: {cafe.Name}, адрес: {cafe.Address}");
        Console.WriteLine($"  Столики: №{table1.Number} на {table1.Seats} мест, №{table2.Number} на {table2.Seats} места\n");

        var start = DateTime.UtcNow.Date.AddDays(1).AddHours(19);
        var evening = new TimeRange(start, start.AddHours(2));

        Console.WriteLine("[2] Пользователь смотрит свободные столики на завтра 19:00–21:00 для 3 гостей");
        foreach (var table in user.ViewAvailableTables(cafe, evening, new GuestsCount(3)))
            Console.WriteLine($"  Свободен столик №{table.Number} на {table.Seats} мест");
        Console.WriteLine();

        Console.WriteLine("[3] Пользователь бронирует столик №1");
        var reservation = user.CreateReservation(table1, evening, new GuestsCount(3));
        Console.WriteLine($"  Бронь создана, статус: {reservation.Status}\n");

        Try("[4] Другой пользователь бронирует столик №1 на пересекающееся время",
            () => user2.CreateReservation(table1, new TimeRange(start.AddMinutes(30), start.AddHours(3)), new GuestsCount(2)));

        Try("[5] Бронь длиннее 3 часов",
            () => new TimeRange(start, start.AddHours(5)));

        Try("[6] 10 гостей за столик на 2 места",
            () => user.CreateReservation(table2, new TimeRange(start.AddHours(4), start.AddHours(6)), new GuestsCount(10)));

        Try("[7] Бронь на прошедшее время",
            () => user.CreateReservation(table2, new TimeRange(DateTime.UtcNow.AddHours(-3), DateTime.UtcNow.AddHours(-2)), new GuestsCount(2)));

        Console.WriteLine("[8] Администратор подтверждает бронь");
        admin.ConfirmReservation(reservation);
        Console.WriteLine($"  Статус: {reservation.Status}, подтвердил: {reservation.ConfirmedBy?.Name}\n");

        var anotherCafe = new Cafe(new Name("Кофейня"), new Address("пр. Мира, 25"));
        var anotherAdmin = new Admin(anotherCafe, new Name("Пётр Сидоров"), new Phone("+79990001122"));
        var reservation2 = user2.CreateReservation(table2, evening, new GuestsCount(2));
        Try("[9] Администратор другого кафе подтверждает бронь",
            () => anotherAdmin.ConfirmReservation(reservation2));

        Console.WriteLine("[10] Администратор отклоняет бронь второго пользователя");
        admin.RejectReservation(reservation2);
        Console.WriteLine($"  Статус: {reservation2.Status}\n");

        Try("[11] Второй пользователь отменяет чужую бронь",
            () => user2.CancelReservation(reservation));

        Try("[12] Администратор удаляет столик, на который есть бронь",
            () => admin.RemoveTable(table1));

        Console.WriteLine("[13] Пользователь отменяет свою бронь");
        user.CancelReservation(reservation);
        Console.WriteLine($"  Статус: {reservation.Status}\n");

        Console.WriteLine("[14] Администратор смотрит брони своего кафе");
        foreach (var r in admin.ViewReservations([reservation, reservation2]))
            Console.WriteLine($"  Столик №{r.Table.Number}, {r.TimeRange.StartTime:g}–{r.TimeRange.EndTime:t}, {r.User.Name}, статус {r.Status}");

        Console.WriteLine("\n=== Демонстрация завершена ===");
    }

    private static void Try(string title, Action action)
    {
        Console.WriteLine(title);
        try
        {
            action();
            Console.WriteLine("  Ошибка: операция должна была быть запрещена!\n");
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or FormatException)
        {
            Console.WriteLine($"  Запрещено: {ex.Message}\n");
        }
    }
}
