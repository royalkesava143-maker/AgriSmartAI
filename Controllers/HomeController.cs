using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AgriSmartAI.Models;
using AgriSmartAI.Data;

namespace AgriSmartAI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> AddCrop()
        {
            var farmer =
                await _userManager.GetUserAsync(User);

            if (farmer == null)
            {
                return Challenge();
            }

            var crop = new Crop
            {
                FarmerName = farmer.FullName
            };

            return View(crop);
        }

        [HttpPost]
        [Authorize(Roles = "Farmer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCrop(
            [Bind("CropName,Quantity,Price,Location")]
            Crop crop)
        {
            var farmer =
                await _userManager.GetUserAsync(User);

            if (farmer == null)
            {
                return Challenge();
            }

            crop.FarmerId = farmer.Id;
            crop.FarmerName = farmer.FullName;

            ModelState.Remove(nameof(Crop.FarmerName));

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
                    HttpContext.RequestServices.GetRequiredService<Microsoft.Extensions.Localization.IStringLocalizer<AgriSmartAI.SharedResource>>()["InvalidCrop"].Value);
            }

            if (ModelState.IsValid)
            {
                crop.CreatedAt = DateTime.UtcNow;

                _context.Crops.Add(crop);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "SuccessMessage";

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