using AgriSmartAI.Data;
using AgriSmartAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriSmartAI.Controllers
{
    [Authorize(Roles = "Farmer")]
    public class FarmerController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;

        public FarmerController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> MyCrops()
        {
            var farmerId = _userManager.GetUserId(User);

            if (farmerId == null)
            {
                return Challenge();
            }

            var crops = await _context.Crops
                .AsNoTracking()
                .Where(c => c.FarmerId == farmerId)
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .ToListAsync();

            return View(crops);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var farmerId = _userManager.GetUserId(User);

            if (farmerId == null)
            {
                return Challenge();
            }

            var crop = await _context.Crops
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.FarmerId == farmerId);

            if (crop == null)
            {
                return NotFound();
            }

            var model = new CropEditViewModel
            {
                Id = crop.Id,
                Version = Convert.ToBase64String(crop.RowVersion),
                CropName = crop.CropName,
                Quantity = crop.Quantity,
                Price = crop.Price,
                Location = crop.Location
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            CropEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            var farmerId = _userManager.GetUserId(User);

            if (farmerId == null)
            {
                return Challenge();
            }

            var crop = await _context.Crops
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.FarmerId == farmerId);

            if (crop == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Version != Convert.ToBase64String(crop.RowVersion))
            {
                TempData["OrderError"] = "OrderConflict";
                return RedirectToAction(nameof(MyCrops));
            }

            crop.CropName = model.CropName;
            crop.Quantity = model.Quantity;
            crop.Price = model.Price;
            crop.Location = model.Location;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["OrderError"] = "OrderConflict";
                return RedirectToAction(nameof(MyCrops));
            }

            TempData["CropUpdated"] = true;

            return RedirectToAction(nameof(MyCrops));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var farmerId = _userManager.GetUserId(User);

            if (farmerId == null)
            {
                return Challenge();
            }

            var crop = await _context.Crops
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.FarmerId == farmerId);

            if (crop == null)
            {
                return NotFound();
            }

            return View(crop);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var farmerId = _userManager.GetUserId(User);

            if (farmerId == null)
            {
                return Challenge();
            }

            var crop = await _context.Crops
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.FarmerId == farmerId);

            if (crop == null)
            {
                return NotFound();
            }

            if (await _context.CropOrders.AnyAsync(o => o.CropId == id))
            {
                TempData["OrderError"] = "CropHasOrders";
                return RedirectToAction(nameof(MyCrops));
            }

            _context.Crops.Remove(crop);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["OrderError"] = "OrderConflict";
                return RedirectToAction(nameof(MyCrops));
            }

            TempData["CropDeleted"] = true;

            return RedirectToAction(nameof(MyCrops));
        }
    }
}