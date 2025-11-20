using AuthDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace AuthDemo.Controllers
{
    public class SettingsController : Controller
    {
        // GET: /Settings/Settings
        public IActionResult Settings()
        {
            var model = new UserProfileViewModel();

            // Restore previously selected language (if any)
            if (TempData.ContainsKey("Language"))
                model.SelectedLanguage = TempData["Language"]?.ToString();

            return View(model);
        }

        // POST: /Settings/UpdateLanguage
        [HttpPost]
        public IActionResult UpdateLanguage(UserProfileViewModel model)
        {
            // Save the user’s chosen language
            TempData["Language"] = model.SelectedLanguage;
            TempData["Message"] = $"Language changed to {model.SelectedLanguage}.";
            return RedirectToAction("Settings");
        }

        // GET: /Settings/Logout
        public IActionResult Logout()
        {
            // TODO: Clear session or auth cookie if implemented
            TempData.Clear();
            return RedirectToAction("Index", "Home");
        }

        // GET: /Settings/History
        public IActionResult History()
        {
            return RedirectToAction("History", "StudentDashboard");
        }
    }
}
