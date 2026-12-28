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
    public class TimeSlotsController : Controller
    {
        private readonly AppDbContext _context;

        public TimeSlotsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(new AddSlotsViewModel
            {
                Date = DateTime.Today.AddDays(1),
                From = new TimeOnly(8, 0),
                To = new TimeOnly(16, 0)
            });
        }

        public async Task<IActionResult> GetEvents(DateTimeOffset start, DateTimeOffset end)
        {
            var from = start.DateTime;
            var to = end.DateTime;
            var slots = await _context.TimeSlots
                .Include(t => t.Reservation)
                .ThenInclude(r => r!.Service)
                .Where(t => t.StartsAt >= from && t.StartsAt < to)
                .ToListAsync();

            var events = new List<object>();
            foreach (var slot in slots)
            {
                string title = "Wolny";
                string color = "#6c757d";

                if (slot.Reservation != null)
                {
                    title = slot.Reservation.Service.Name + " " + slot.Reservation.LicensePlate;
                    color = slot.Reservation.Status == ReservationStatus.Approved ? "#198754" : "#b45309";
                }

                events.Add(new { id = slot.Id, title, start = slot.StartsAt, end = slot.EndsAt, color, isFree = slot.Reservation == null });
            }

            return Json(events);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddSlotsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var day = model.Date!.Value.Date;
            var nextDay = day.AddDays(1);
            var start = day + model.From!.Value.ToTimeSpan();
            var end = day + model.To!.Value.ToTimeSpan();

            if (start <= DateTime.Now)
            {
                ModelState.AddModelError("Date", "Termin musi być w przyszłości");
                return View("Index", model);
            }

            var existing = await _context.TimeSlots
                .Where(t => t.StartsAt >= day && t.StartsAt < nextDay)
                .ToListAsync();

            int added = 0;
            while (start.AddMinutes(model.DurationMinutes) <= end)
            {
                var slotEnd = start.AddMinutes(model.DurationMinutes);
                if (!existing.Any(t => t.StartsAt < slotEnd && t.EndsAt > start))
                {
                    _context.TimeSlots.Add(new TimeSlot { StartsAt = start, DurationMinutes = model.DurationMinutes });
                    added++;
                }
                start = slotEnd;
            }

            await _context.SaveChangesAsync();

            if (added > 0)
            {
                TempData["Success"] = "Liczba dodanych terminów: " + added;
            }
            else
            {
                TempData["Error"] = "Nie dodano terminów. Godziny są zajęte albo przedział jest za krótki.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var slot = await _context.TimeSlots
                .Include(t => t.Reservation)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (slot == null)
            {
                return NotFound();
            }
            if (slot.Reservation != null)
            {
                TempData["Error"] = "Nie można usunąć zajętego terminu.";
                return RedirectToAction("Index");
            }

            _context.TimeSlots.Remove(slot);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Termin został usunięty.";
            return RedirectToAction("Index");
        }
    }
}
