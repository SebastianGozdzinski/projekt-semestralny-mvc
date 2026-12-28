using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyjniaReczna.Data;
using MyjniaReczna.Models;
using MyjniaReczna.ViewModels;

namespace MyjniaReczna.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var weekLater = today.AddDays(7);
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var monthEnd = monthStart.AddMonths(1);

            var model = new DashboardViewModel();

            model.PendingCount = await _context.Reservations
                .CountAsync(r => r.Date > now && r.Status == ReservationStatus.Pending);

            model.ActiveCount = model.PendingCount + await _context.Reservations
                .CountAsync(r => r.Date > now && r.Status == ReservationStatus.Approved);

            model.FreeSlotsCount = await _context.TimeSlots
                .CountAsync(t => t.StartsAt > now && t.StartsAt < weekLater && t.Reservation == null);

            model.TodayReservations = await _context.Reservations
                .Include(r => r.Service)
                .Include(r => r.User)
                .Where(r => r.Date >= today && r.Date < tomorrow && r.TimeSlotId != null)
                .OrderBy(r => r.Date)
                .ToListAsync();

            var monthReservations = await _context.Reservations
                .Include(r => r.Service)
                .Where(r => r.Date >= monthStart && r.Date < monthEnd && r.Status == ReservationStatus.Approved)
                .ToListAsync();

            model.MonthIncome = monthReservations.Sum(r => r.Price);
            model.ServiceStats = monthReservations
                .GroupBy(r => r.Service.Name)
                .Select(g => new ServiceStat { Name = g.Key, Count = g.Count() })
                .OrderByDescending(s => s.Count)
                .ToList();

            return View(model);
        }
    }
}
