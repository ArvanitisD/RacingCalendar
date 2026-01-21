using RacingCalendar;

class RacingCalendarApp
{
    static void Main(string[] args)
    {
        Stack<Driver> waitinglist = new Stack<Driver>();

        // Add drivers to the waiting list
        waitinglist.Push(new Driver("Bob Racer"));
        waitinglist.Push(new Driver("Charlie Quick"));
        waitinglist.Push(new Driver("Diana Flash"));

        Driver driver = waitinglist.Pop();
        Console.WriteLine($"Next driver taken from waiting list: {driver.Name}");

        // Create a Race list
        List<Race> RacingCalendar = new List<Race>
        {
            new Race("Desert GP", new DateTime(2026, 3, 15), "Sahara Track"),
            new Race("Mountain Challenge", new DateTime(2026, 5, 2), "Alpine Circuit"),
            new Race("Night Speed Run", new DateTime(2026, 7, 20), "Neon City Track"),
            new Race("Coastal Rally", new DateTime(2026, 9, 10), "Oceanview Raceway"),
        };

        Console.WriteLine("Racing Calendar");

        foreach (Race race in RacingCalendar)
        {
            race.Print();
        }
        Driver d1 = new Driver("Alice Speedster");
        RacingCalendar[0].AddDriver(d1);
        Console.WriteLine(d1.Name);
    }
}


