
using Microsoft.AspNetCore.Mvc;
using AgriSmartAI.Models;
using System.Collections.Generic;

namespace AgriSmartAI.Controllers
{
    public class HomeController : Controller
    {
        private static readonly List<Crop> crops = new List<Crop>();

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
        public IActionResult AddCrop(Crop crop)
        {
            if (ModelState.IsValid)
            {
                crop.Id = crops.Count + 1;
                crops.Add(crop);

                TempData["SuccessMessage"] =
                    "Your crop has been submitted successfully!";

                return RedirectToAction("Buyer");
            }

            return View(crop);
        }

        public IActionResult Buyer()
        {
            return View(crops);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
