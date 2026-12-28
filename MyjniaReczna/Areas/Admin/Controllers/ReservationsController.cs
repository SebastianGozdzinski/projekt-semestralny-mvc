using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyjniaReczna.Data;
using MyjniaReczna.Models;
using MyjniaReczna.Services;

namespace MyjniaReczna.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public ReservationsController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index(ReservationStatus? status)
        {
            var reservations = _context.Reservations
                .Include(r => r.Service)
                .Include(r => r.User)
                .AsQueryable();

            if (status != null)
            {
                reservations = reservations.Where(r => r.Status == status);
            }

            ViewBag.Status = status;
            return View(await reservations.OrderByDescending(r => r.Date).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var reservation = await GetReservation(id);
            if (reservation == null)
            {
                return NotFound();
            }
            if (reservation.Status != ReservationStatus.Pending || !reservation.CanBeChanged())
            {
                TempData["Error"] = "Nie można zatwierdzić tej rezerwacji.";
                return RedirectToAction("Index");
            }

            reservation.Status = ReservationStatus.Approved;
            await _context.SaveChangesAsync();
            await _emailService.SendReservationEmail(reservation, reservation.User.Email!);

            TempData["Success"] = "Rezerwacja została zatwierdzona.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var reservation = await GetReservation(id);
            if (reservation == null)
            {
                return NotFound();
            }
            if (!reservation.CanBeChanged())
            {
                TempData["Error"] = "Nie można odrzucić tej rezerwacji.";
                return RedirectToAction("Index");
            }

            reservation.Status = ReservationStatus.Rejected;
            reservation.TimeSlotId = null;
            await _context.SaveChangesAsync();
            await _emailService.SendReservationEmail(reservation, reservation.User.Email!);

            TempData["Success"] = "Rezerwacja została odrzucona.";
            return RedirectToAction("Index");
        }

        private async Task<Reservation?> GetReservation(int id)
        {
            return await _context.Reservations
                .Include(r => r.Service)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}
