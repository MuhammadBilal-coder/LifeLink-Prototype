using LifeLinkPrototype.Services;
using Microsoft.AspNetCore.Mvc;

namespace LifeLinkPrototype.Controllers
{
    public class DonorController : Controller
    {
        private readonly DemoDataService _db;
        public DonorController(DemoDataService db) => _db = db;

        public IActionResult Dashboard()
        {
            ViewBag.UserName = AccountController.GetName(HttpContext);
            var myCity = "Lahore"; // demo
            var openReq = _db.Requests.Where(r => r.Status is "Approved" or "Pending").OrderByDescending(r => r.CreatedAt).ToList();
            ViewBag.MyCity = myCity;
            return View(openReq);
        }

        public IActionResult ToggleAvailability(int id)
        {
            _db.ToggleDonorAvailability(id);
            return RedirectToAction("DonorDirectory");
        }

        public IActionResult DonorDirectory()
        {
            ViewBag.UserName = AccountController.GetName(HttpContext);
            return View(_db.Donors);
        }

        public IActionResult Accept(int id)
        {
            _db.MarkMatched(id);
            return RedirectToAction("Dashboard");
        }
    }
}
