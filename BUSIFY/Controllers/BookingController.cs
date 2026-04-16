using BUSIFY.Data;
using BUSIFY.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BUSIFY.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> SelectSeat(int id)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Route)
                .Include(s => s.Bus)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null) return NotFound();

            var bookedSeats = await _context.Bookings
                .Where(b => b.ScheduleId == id)
                .Select(b => b.SeatNumber)
                .ToListAsync();

            ViewBag.BookedSeats = bookedSeats;
            return View(schedule);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmBooking(int scheduleId, int seatNumber)
        {
            var alreadyBooked = await _context.Bookings
                .AnyAsync(b => b.ScheduleId == scheduleId && b.SeatNumber == seatNumber);

            if (alreadyBooked)
            {
                TempData["Error"] = "That seat was just taken. Please pick another.";
                return RedirectToAction("SelectSeat", new { id = scheduleId });
            }

            var schedule = await _context.Schedules
                .Include(s => s.Route)
                .Include(s => s.Bus)
                .FirstOrDefaultAsync(s => s.Id == scheduleId);

            ViewBag.ScheduleId = scheduleId;
            ViewBag.SeatNumber = seatNumber;
            return View(schedule);
        }

        [HttpPost]
        public async Task<IActionResult> Pay(int scheduleId, int seatNumber)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var booking = new Booking
            {
                UserId = userId ?? "",
                ScheduleId = scheduleId,
                SeatNumber = seatNumber,
                BookingDate = DateTime.Now,
                IsPaid = true,
                TicketCode = "BUS-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction("Ticket", new { id = booking.Id });
        }

        public async Task<IActionResult> Ticket(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Schedule)
                    .ThenInclude(s => s!.Route)
                .Include(b => b.Schedule)
                    .ThenInclude(s => s!.Bus)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();
            return View(booking);
        }

        public async Task<IActionResult> MyBookings()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var bookings = await _context.Bookings
                .Include(b => b.Schedule)
                    .ThenInclude(s => s!.Route)
                .Include(b => b.Schedule)
                    .ThenInclude(s => s!.Bus)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }
    }
}