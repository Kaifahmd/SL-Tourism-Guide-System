using Microsoft.AspNetCore.Mvc;

namespace SL_TourismGuide.Controllers
{
    public class LanguageController : Controller
    {
        public IActionResult Set(string lang, string returnUrl = "/")
        {
            if (string.IsNullOrEmpty(lang))
                lang = "en";

            HttpContext.Session.SetString("Lang", lang);

            return Redirect(returnUrl);
        }
    }
}