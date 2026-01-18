using LifeLinkPrototype.Services;
using Microsoft.AspNetCore.Mvc;

namespace LifeLinkPrototype.Controllers
{
    public class HospitalController : Controller
    {
        private readonly DemoDataService _db;

        public HospitalController(DemoDataService db)
        {
            _db = db;
        }

        // Dashboard: view all blood requests
        public IActionResult Dashboard()
        {
            ViewBag.UserName = AccountController.GetName(HttpContext);
            var allRequests = _db.Requests
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            return View(allRequests);
        }

        // Approve a blood request (KILLER functionality)
        public IActionResult Approve(int id)
        {
            _db.ApproveRequest(id);

            // Toast notification for UI feedback
            TempData["toast"] = $"Request #{id} approved successfully (demo).";

            return RedirectToAction("Dashboard");
        }

        // View all donors
        public IActionResult Donors()
        {
            ViewBag.UserName = AccountController.GetName(HttpContext);
            return View(_db.Donors);
        }

        // Verify / Unverify donor
        public IActionResult Verify(int id, bool v)
        {
            _db.VerifyDonor(id, v);

            TempData["toast"] = v
                ? "Donor verified successfully."
                : "Donor unverified.";

            return RedirectToAction("Donors");
        }
    }
}
