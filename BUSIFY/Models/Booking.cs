using System;

namespace BUSIFY.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ScheduleId { get; set; }
        public int SeatNumber { get; set; }
        public DateTime BookingDate { get; set; }
        public bool IsPaid { get; set; }
        public string TicketCode { get; set; }

        public Schedule Schedule { get; set; }
    }
}