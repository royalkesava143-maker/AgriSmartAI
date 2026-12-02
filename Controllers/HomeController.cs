using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriSmartAI.Models;
using AgriSmartAI.Data;

namespace AgriSmartAI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddCrop()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCrop(
            [Bind("FarmerName,CropName,Quantity,Price,Location")]
            Crop crop)
        {
            string[] allowedCrops =
            {
                "Rice",
                "Tomatoes",
                "Potatoes",
                "Other"
            };

            if (!allowedCrops.Contains(crop.CropName))
            {
                ModelState.AddModelError(
                    nameof(Crop.CropName),
                    "Please select a valid crop.");
            }

            if (ModelState.IsValid)
            {
                crop.CreatedAt = DateTime.UtcNow;

                _context.Crops.Add(crop);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "SuccessMessage";

                return RedirectToAction("Buyer");
            }

            return View(crop);
        }

        public async Task<IActionResult> Buyer()
        {
            var crops = await _context.Crops
                .AsNoTracking()
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .ToListAsync();

            return View(crops);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}