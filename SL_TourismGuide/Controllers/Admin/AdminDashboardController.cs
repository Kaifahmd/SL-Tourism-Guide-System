using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SL_TourismGuide.Controllers.Admin
{
    public class AdminDashboardController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                context.Result = RedirectToAction("Login", "AdminAccount");
                return;
            }

            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}