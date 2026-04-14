using BUSIFY.Models;
using Microsoft.EntityFrameworkCore;

namespace BUSIFY.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Seed Routes
            if (!context.Routes.Any())
            {
                context.Routes.AddRange(
                    new Routes { From = "Kampala", To = "Gulu", Price = 25000, DurationMinutes = 240 },
                    new Routes { From = "Kampala", To = "Mbarara", Price = 20000, DurationMinutes = 180 },
                    new Routes { From = "Kampala", To = "Jinja", Price = 10000, DurationMinutes = 90 },
                    new Routes { From = "Kampala", To = "Mbale", Price = 15000, DurationMinutes = 150 },
                    new Routes { From = "Kampala", To = "Fortportal", Price = 22000, DurationMinutes = 210 }
                );
                context.SaveChanges();
            }

            // Seed Buses
            if (!context.Buses.Any())
            {
                context.Buses.AddRange(
                    new Bus { BusNumber = "UAX 001A", OperatorName = "Gateway Bus", TotalSeats = 49 },
                    new Bus { BusNumber = "UAX 002B", OperatorName = "Link Bus", TotalSeats = 49 },
                    new Bus { BusNumber = "UAX 003C", OperatorName = "Jaguar Bus", TotalSeats = 49 }
                );
                context.SaveChanges();
            }

            // Seed Schedules
            if (!context.Schedules.Any())
            {
                context.Schedules.AddRange(
                    new Schedule
                    {
                        RouteId = 1,
                        BusId = 1,
                        DepartureTime = DateTime.Today.AddHours(7),
                        ArrivalTime = DateTime.Today.AddHours(11)
                    },
                    new Schedule
                    {
                        RouteId = 1,
                        BusId = 2,
                        DepartureTime = DateTime.Today.AddHours(10),
                        ArrivalTime = DateTime.Today.AddHours(14)
                    },
                    new Schedule
                    {
                        RouteId = 2,
                        BusId = 3,
                        DepartureTime = DateTime.Today.AddHours(8),
                        ArrivalTime = DateTime.Today.AddHours(11)
                    },
                    new Schedule
                    {
                        RouteId = 3,
                        BusId = 1,
                        DepartureTime = DateTime.Today.AddHours(9),
                        ArrivalTime = DateTime.Today.AddHours(10).AddMinutes(30)
                    },
                    new Schedule
                    {
                        RouteId = 4,
                        BusId = 2,
                        DepartureTime = DateTime.Today.AddHours(6),
                        ArrivalTime = DateTime.Today.AddHours(8).AddMinutes(30)
                    }
                );
                context.SaveChanges();
            }
        }
    }
}