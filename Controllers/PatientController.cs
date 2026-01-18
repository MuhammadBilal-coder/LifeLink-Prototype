using LifeLinkPrototype.Models;
using LifeLinkPrototype.Services;
using Microsoft.AspNetCore.Mvc;

namespace LifeLinkPrototype.Controllers
{
    public class PatientController : Controller
    {
        private readonly DemoDataService _db;
        public PatientController(DemoDataService db) => _db = db;

        public IActionResult Dashboard()
        {
            ViewBag.UserName = AccountController.GetName(HttpContext);
            var requests = _db.Requests.OrderByDescending(r => r.CreatedAt).ToList();
            return View(requests);
        }

        [HttpGet]
        public IActionResult CreateRequest()
        {
            ViewBag.UserName = AccountController.GetName(HttpContext);
            return View(new BloodRequest { PatientName = AccountController.GetName(HttpContext), Units = 2, Urgency = "Emergency" });
        }

        [HttpPost]
        public IActionResult CreateRequest(BloodRequest req)
        {
            req.PatientName = AccountController.GetName(HttpContext);
            _db.CreateRequest(req);
            return RedirectToAction("Dashboard");
        }

        public IActionResult Matches(int id)
        {
            ViewBag.UserName = AccountController.GetName(HttpContext);
            var req = _db.Requests.FirstOrDefault(r => r.Id == id);
            if (req == null) return RedirectToAction("Dashboard");

            ViewBag.Request = req;
            var matches = _db.MatchDonors(req.BloodGroup, req.City).ToList();
            return View(matches);
        }
    }
}
