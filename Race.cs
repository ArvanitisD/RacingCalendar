using RacingCalendar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;



namespace RacingCalendar
{

    public class Race
    {
        public string Race_name { get; set; }
        public DateTime Date { get; set; }

        public string Track_name { get; set; }

        // List to hold drivers
        private List<Driver> drivers = new List<Driver>();
        private const int MaxDrivers = 20;


        public Race(string race_name, DateTime date, string track_name)
        {
            Race_name = race_name;
            Date = date;
            Track_name = track_name;

        }

        public void Print()
        {
            Console.WriteLine($"Race: {Race_name} | Date: {Date: dd/MM/yyyy} | Track: {Track_name}");
        }

        public void AddDriver(Driver driver)
        {
            if (drivers.Count < MaxDrivers)
            {
                drivers.Add(driver);
                Console.WriteLine($"{driver.Name} added to {Race_name}");
            }
            else
            {
                Console.WriteLine($"Cannot add {driver.Name } to {Race_name} : grid id full");
            }
           
        } 
    }
}

    