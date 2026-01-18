using LifeLinkPrototype.Models;
using Microsoft.AspNetCore.Mvc;

namespace LifeLinkPrototype.Controllers
{
    public class AccountController : Controller
    {
        private const string SessRole = "role";
        private const string SessName = "name";

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string fullName, UserRole role)
        {
            fullName = string.IsNullOrWhiteSpace(fullName) ? "Demo User" : fullName.Trim();

            HttpContext.Session.SetString(SessName, fullName);
            HttpContext.Session.SetString(SessRole, role.ToString());

            return role switch
            {
                UserRole.Patient => RedirectToAction("Dashboard", "Patient"),
                UserRole.Donor => RedirectToAction("Dashboard", "Donor"),
                _ => RedirectToAction("Dashboard", "Hospital")
            };
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public static string GetName(HttpContext ctx) => ctx.Session.GetString(SessName) ?? "Demo User";
        public static UserRole? GetRole(HttpContext ctx)
        {
            var r = ctx.Session.GetString(SessRole);
            if (Enum.TryParse<UserRole>(r, out var role)) return role;
            return null;
        }
    }
}
