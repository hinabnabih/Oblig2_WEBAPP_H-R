using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HomecareApp.Models;
using HomecareApp.ViewModels;

namespace HomecareApp.Controllers
{
    public class AvailableDayController : Controller
    {
        private readonly HomecareDbContext _context;

        public AvailableDayController(HomecareDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Table()
        {
            var availableDays = await _context.AvailableDays.ToListAsync();
            var viewModel = new ItemListViewModel(availableDays, "Table");
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AvailableDay availableDay)
        {
            if (ModelState.IsValid)
            {
                _context.AvailableDays.Add(availableDay);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Table));
            }
            return View(availableDay);
        }

        // Update og Delete metoder lignende som i demoene
    }
}