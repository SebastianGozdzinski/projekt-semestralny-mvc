using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyjniaReczna.Data;
using MyjniaReczna.Models;
using MyjniaReczna.Services;
using MyjniaReczna.ViewModels;

namespace MyjniaReczna.Controllers
{
    [Authorize(Roles = "User")]
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailService _emailService;

        public ReservationsController(AppDbContext context, UserManager<AppUser> userManager, EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var reservations = await _context.Reservations
                .Include(r => r.Service)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.Date)
                .ToListAsync();

            return View(reservations);
        }

        public async Task<IActionResult> Create(int? serviceId)
        {
            await LoadServices(null);
            return View(new ReservationViewModel { ServiceId = serviceId, Date = DateTime.Today.AddDays(1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationViewModel model)
        {
            var reservation = new Reservation
            {
                UserId = _userManager.GetUserId(User)!,
                CreatedAt = DateTime.Now
            };

            if (!await SaveReservation(reservation, model))
            {
                await LoadServices(null);
                return View(model);
            }

            TempData["Success"] = "Rezerwacja została dodana i czeka na zatwierdzenie.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var reservation = await GetUserReservation(id);
            if (reservation == null)
            {
                return NotFound();
            }
            if (!reservation.CanBeChanged())
            {
                TempData["Error"] = "Tej rezerwacji nie można już zmienić.";
                return RedirectToAction("Index");
            }

            await LoadServices(reservation.ServiceId);
            return View(new ReservationViewModel
            {
                Id = reservation.Id,
                ServiceId = reservation.ServiceId,
                Date = reservation.Date.Date,
                TimeSlotId = reservation.TimeSlotId,
                LicensePlate = reservation.LicensePlate,
                CarModel = reservation.CarModel,
                Notes = reservation.Notes
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ReservationViewModel model)
        {
            var reservation = await GetUserReservation(id);
            if (reservation == null)
            {
                return NotFound();
            }
            if (!reservation.CanBeChanged())
            {
                TempData["Error"] = "Tej rezerwacji nie można już zmienić.";
                return RedirectToAction("Index");
            }

            int oldServiceId = reservation.ServiceId;
            if (!await SaveReservation(reservation, model))
            {
                await LoadServices(oldServiceId);
                return View(model);
            }

            TempData["Success"] = "Zmiany zostały zapisane. Rezerwacja czeka na ponowne zatwierdzenie.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var reservation = await GetUserReservation(id);
            if (reservation == null)
            {
                return NotFound();
            }
            if (!reservation.CanBeChanged())
            {
                TempData["Error"] = "Tej rezerwacji nie można już zmienić.";
                return RedirectToAction("Index");
            }

            reservation.Status = ReservationStatus.Cancelled;
            reservation.TimeSlotId = null;
            await _context.SaveChangesAsync();
            await _emailService.SendReservationEmail(reservation, User.Identity!.Name!);

            TempData["Success"] = "Rezerwacja została anulowana.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> GetFreeSlots(int serviceId, DateTime date, int reservationId)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var nextDay = date.Date.AddDays(1);
            var slots = await _context.TimeSlots
                .Where(t => t.StartsAt >= date.Date && t.StartsAt < nextDay && t.StartsAt > DateTime.Now)
                .Where(t => t.DurationMinutes >= service.DurationMinutes)
                .Where(t => t.Reservation == null || (t.Reservation.Id == reservationId && t.Reservation.UserId == userId))
                .OrderBy(t => t.StartsAt)
                .ToListAsync();

            return Json(slots.Select(t => new
            {
                id = t.Id,
                start = t.StartsAt.ToString("HH:mm"),
                end = t.StartsAt.AddMinutes(service.DurationMinutes).ToString("HH:mm")
            }));
        }

        private async Task<bool> SaveReservation(Reservation reservation, ReservationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return false;
            }

            var service = await _context.Services.FindAsync(model.ServiceId);
            if (service == null || (!service.IsActive && service.Id != reservation.ServiceId))
            {
                ModelState.AddModelError("ServiceId", "Ta usługa nie jest dostępna");
                return false;
            }

            var slot = await _context.TimeSlots
                .Include(t => t.Reservation)
                .FirstOrDefaultAsync(t => t.Id == model.TimeSlotId);

            if (slot == null || slot.StartsAt <= DateTime.Now || (slot.Reservation != null && slot.Reservation.Id != reservation.Id))
            {
                ModelState.AddModelError("TimeSlotId", "Ten termin jest już zajęty");
                return false;
            }
            if (slot.DurationMinutes < service.DurationMinutes)
            {
                ModelState.AddModelError("TimeSlotId", "Ten termin jest za krótki dla wybranej usługi");
                return false;
            }

            if (reservation.ServiceId != service.Id)
            {
                reservation.Price = service.Price;
            }
            reservation.ServiceId = service.Id;
            reservation.Service = service;
            reservation.TimeSlotId = slot.Id;
            reservation.Date = slot.StartsAt;
            reservation.Status = ReservationStatus.Pending;
            reservation.LicensePlate = model.LicensePlate.ToUpper();
            reservation.CarModel = model.CarModel;
            reservation.Notes = model.Notes;

            if (reservation.Id == 0)
            {
                _context.Reservations.Add(reservation);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("TimeSlotId", "Ten termin jest już zajęty");
                return false;
            }

            await _emailService.SendReservationEmail(reservation, User.Identity!.Name!);
            return true;
        }

        private async Task<Reservation?> GetUserReservation(int id)
        {
            var userId = _userManager.GetUserId(User);
            return await _context.Reservations
                .Include(r => r.Service)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        }

        private async Task LoadServices(int? currentServiceId)
        {
            var services = await _context.Services
                .Where(s => s.IsActive || s.Id == currentServiceId)
                .OrderBy(s => s.Name)
                .ToListAsync();

            ViewBag.Services = services
                .Select(s => new SelectListItem(s.Name + " - " + s.Price.ToString("0.00") + " zł, " + s.DurationMinutes + " min", s.Id.ToString()))
                .ToList();
        }
    }
}
