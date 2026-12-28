using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyjniaReczna.Data;
using MyjniaReczna.Models;

namespace MyjniaReczna.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ServicesController : Controller
    {
        private readonly AppDbContext _context;

        public ServicesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Services.OrderBy(s => s.Name).ToListAsync());
        }

        public IActionResult Create()
        {
            return View(new Service { DurationMinutes = 60 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Price,DurationMinutes,IsActive")] Service service)
        {
            if (!ModelState.IsValid)
            {
                return View(service);
            }

            _context.Services.Add(service);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Usługa została dodana.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }
            return View(service);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,DurationMinutes,IsActive")] Service service)
        {
            if (id != service.Id || !await _context.Services.AnyAsync(s => s.Id == id))
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(service);
            }

            _context.Services.Update(service);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Usługa została zapisana.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            if (await _context.Reservations.AnyAsync(r => r.ServiceId == id))
            {
                TempData["Error"] = "Nie można usunąć usługi, która ma rezerwacje. Możesz ją ukryć w edycji.";
                return RedirectToAction("Index");
            }

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Usługa została usunięta.";
            return RedirectToAction("Index");
        }
    }
}
