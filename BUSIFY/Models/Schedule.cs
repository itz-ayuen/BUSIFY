using System;

namespace BUSIFY.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int RouteId { get; set; }
        public int BusId { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }

        public Routes Route { get; set; }
        public Bus Bus { get; set; }
    }
}