using Assignment_session_3;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("========== Cinema Opened ==========");
        var cinema = new Cinema("Cinema hall 1");


        Console.WriteLine("========== All Tickets ==========");
        cinema.AddTicket(new StandardTicket("Inception", 120m, "A-5"));
        cinema.AddTicket(new VIPTicket("Avengers", 200m, true));
        cinema.AddTicket(new IMAXTicket("Dune", 180m, false));

        cinema.PrintAllTickets();

        var groupDiscount = BookingHelper.CalcGroupDiscount(5, 100m);

        Console.WriteLine("========== Cinema Statistics ==========");
        Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTickets}");

        Console.WriteLine(BookingHelper.GenerateBookingReference());
        Console.WriteLine(BookingHelper.GenerateBookingReference());
        Console.WriteLine(groupDiscount);

        Console.WriteLine("========== Cinema Closed ==========");
        cinema.CloseCinema();
    }
}