using BUSIFY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BUSIFY.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Results(string from, string to, DateTime? date)
        {
            var schedules = await _context.Schedules
                .Include(s => s.Route)
                .Include(s => s.Bus)
                .Where(s => s.Route != null &&
                            s.Route.From == from &&
                            s.Route.To == to)
                .ToListAsync();

            ViewBag.From = from;
            ViewBag.To = to;
            ViewBag.Date = date?.ToString("yyyy-MM-dd");

            return View(schedules);
        }
    }
}