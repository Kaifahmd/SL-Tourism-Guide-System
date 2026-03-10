using Microsoft.AspNetCore.Mvc;

namespace SL_TourismGuide.Controllers.Admin
{
    public class AdminAccountController : Controller
    {
        private readonly IConfiguration _config;

        public AdminAccountController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var adminUser = _config["AdminCredentials:Username"];
            var adminPass = _config["AdminCredentials:Password"];

            if (username == adminUser && password == adminPass)
            {
                HttpContext.Session.SetString("IsAdminLoggedIn", "true");
                return RedirectToAction("Index", "AdminDashboard");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}