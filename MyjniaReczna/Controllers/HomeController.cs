using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyjniaReczna.Data;
using MyjniaReczna.ViewModels;

namespace MyjniaReczna.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _context.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();

            return View(services);
        }

        public IActionResult Error(int? code)
        {
            var model = new ErrorViewModel { Message = "Wystąpił błąd. Spróbuj ponownie." };

            if (code == 404)
            {
                model.Message = "Nie znaleziono strony.";
            }

            return View(model);
        }
    }
}
