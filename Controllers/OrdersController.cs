using AgriSmartAI.Data;
using AgriSmartAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AgriSmartAI.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _users;
        private readonly IStringLocalizer<SharedResource> _text;

        public OrdersController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> users,
            IStringLocalizer<SharedResource> text)
        {
            _context = context;
            _users = users;
            _text = text;
        }

        private static OrderRequestViewModel BuildModel(
            Crop crop, int quantity = 1)
        {
            return new OrderRequestViewModel
            {
                CropId = crop.Id,
                CropName = crop.CropName,
                FarmerName = crop.FarmerName,
                AvailableQuantity = crop.Quantity,
                UnitPrice = crop.Price,
                Quantity = quantity
            };
        }

        [HttpGet]
        [Authorize(Roles = "Buyer")]
        [ActionName("Request")]
        public async Task<IActionResult> RequestOrder(int id)
        {
            var buyerId = _users.GetUserId(User);

            if (buyerId == null)
                return Challenge();

            var crop = await _context.Crops
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.FarmerId != null &&
                    c.FarmerId != buyerId &&
                    c.Quantity > 0);

            if (crop == null)
                return NotFound();

            return View(BuildModel(crop));
        }

        [HttpPost]
        [Authorize(Roles = "Buyer")]
        [ValidateAntiForgeryToken]
        [ActionName("Request")]
        public async Task<IActionResult> RequestOrder(
            int id, int quantity, decimal quotedPrice, Guid requestId)
        {
            var buyerId = _users.GetUserId(User);

            if (buyerId == null)
                return Challenge();

            var crop = await _context.Crops
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.Id == id &&
                    c.FarmerId != null &&
                    c.FarmerId != buyerId);

            if (crop == null)
                return NotFound();

            var model = BuildModel(crop, quantity);
            if (requestId == Guid.Empty)
                return BadRequest();

            if (await _context.CropOrders.AnyAsync(o => o.BuyerId == buyerId && o.RequestId == requestId))
                return RedirectToAction(nameof(MyOrders));

            model.RequestId = requestId;

            if (quantity <= 0 || quantity > crop.Quantity)
            {
                ModelState.AddModelError(
                    nameof(model.Quantity),
                    _text["InsufficientStock"].Value);
            }

            if (quotedPrice != crop.Price)
            {
                ModelState.AddModelError(
                    string.Empty,
                    _text["PriceChanged"].Value);
            }

            if (!ModelState.IsValid)
                return View(model);

            var order = new CropOrder
            {
                CropId = crop.Id,
                RequestId = requestId,
                CropName = crop.CropName,
                BuyerId = buyerId,
                FarmerId = crop.FarmerId!,
                Quantity = quantity,
                UnitPrice = crop.Price,
                TotalAmount = quantity * crop.Price,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.CropOrders.Add(order);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (await _context.CropOrders.AsNoTracking().AnyAsync(o => o.BuyerId == buyerId && o.RequestId == requestId))
                    return RedirectToAction(nameof(MyOrders));

                ModelState.AddModelError(
                    string.Empty,
                    _text["OrderConflict"].Value);

                return View(model);
            }

            TempData["OrderMessage"] = "OrderSubmitted";

            return RedirectToAction(nameof(MyOrders));
        }

        [HttpGet]
        [Authorize(Roles = "Buyer")]
        public async Task<IActionResult> MyOrders()
        {
            var buyerId = _users.GetUserId(User);

            if (buyerId == null)
                return Challenge();

            var orders = await _context.CropOrders
                .AsNoTracking()
                .Include(o => o.Farmer)
                .Where(o => o.BuyerId == buyerId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        [HttpGet]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> Incoming()
        {
            var farmerId = _users.GetUserId(User);

            if (farmerId == null)
                return Challenge();

            var orders = await _context.CropOrders
                .AsNoTracking()
                .Include(o => o.Buyer)
                .Where(o => o.FarmerId == farmerId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        [HttpPost]
        [Authorize(Roles = "Farmer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var farmerId = _users.GetUserId(User);

            if (farmerId == null)
                return Challenge();

            var order = await _context.CropOrders
                .Include(o => o.Crop)
                .FirstOrDefaultAsync(o =>
                    o.Id == id &&
                    o.FarmerId == farmerId);

            if (order == null)
                return NotFound();

            if (order.Status != OrderStatus.Pending)
            {
                TempData["OrderError"] = "OrderConflict";
                return RedirectToAction(nameof(Incoming));
            }

            if (order.Crop.FarmerId != farmerId ||
                order.Crop.CropName != order.CropName)
            {
                TempData["OrderError"] = "OrderConflict";
                return RedirectToAction(nameof(Incoming));
            }

            if (order.Crop.Quantity < order.Quantity)
            {
                TempData["OrderError"] = "InsufficientStock";
                return RedirectToAction(nameof(Incoming));
            }

            order.Crop.Quantity -= order.Quantity;
            order.Status = OrderStatus.Accepted;
            order.UpdatedAt = DateTime.UtcNow;

            try
            {
                // Both changes are saved atomically.
                // RowVersion prevents conflicting updates.
                await _context.SaveChangesAsync();

                TempData["OrderMessage"] = "OrderAccepted";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["OrderError"] = "OrderConflict";
            }
            catch (DbUpdateException)
            {
                TempData["OrderError"] = "OrderConflict";
            }

            return RedirectToAction(nameof(Incoming));
        }

        [HttpPost]
        [Authorize(Roles = "Farmer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var farmerId = _users.GetUserId(User);

            if (farmerId == null)
                return Challenge();

            var order = await _context.CropOrders
                .FirstOrDefaultAsync(o =>
                    o.Id == id &&
                    o.FarmerId == farmerId);

            if (order == null)
                return NotFound();

            if (order.Status != OrderStatus.Pending)
            {
                TempData["OrderError"] = "OrderConflict";
                return RedirectToAction(nameof(Incoming));
            }

            order.Status = OrderStatus.Rejected;
            order.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
                TempData["OrderMessage"] = "OrderRejected";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["OrderError"] = "OrderConflict";
            }

            return RedirectToAction(nameof(Incoming));
        }

        [HttpPost]
        [Authorize(Roles = "Buyer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var buyerId = _users.GetUserId(User);

            if (buyerId == null)
                return Challenge();

            var order = await _context.CropOrders
                .FirstOrDefaultAsync(o =>
                    o.Id == id &&
                    o.BuyerId == buyerId);

            if (order == null)
                return NotFound();

            if (order.Status != OrderStatus.Pending)
            {
                TempData["OrderError"] = "OrderConflict";
                return RedirectToAction(nameof(MyOrders));
            }

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
                TempData["OrderMessage"] = "OrderCancelled";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["OrderError"] = "OrderConflict";
            }

            return RedirectToAction(nameof(MyOrders));
        }
    }
}