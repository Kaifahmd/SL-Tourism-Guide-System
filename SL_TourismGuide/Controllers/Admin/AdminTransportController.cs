using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;
using SL_TourismGuide.Models;
using SL_TourismGuide.ViewModels;

namespace SL_TourismGuide.Controllers.Admin
{
    public class AdminTransportController : Controller
    {
        private readonly AppDbContext _db;

        public AdminTransportController(AppDbContext db)
        {
            _db = db;
        }

        private bool IsAdmin()
            => HttpContext.Session.GetString("IsAdminLoggedIn") == "true";

        private IActionResult AdminGate()
            => RedirectToAction("Login", "AdminAccount");

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return AdminGate();

            var routes = await _db.TransportRoutes
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(routes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin()) return AdminGate();
            return View(new TransportFormVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransportFormVM vm)
        {
            if (!IsAdmin()) return AdminGate();

            if (!ModelState.IsValid)
                return View(vm);

            var entity = new TransportRoute
            {
                From = vm.From,
                To = vm.To,
                RouteType = vm.RouteType,
                ScheduleText = vm.ScheduleText,
                Notes = vm.Notes
            };

            _db.TransportRoutes.Add(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return AdminGate();

            var entity = await _db.TransportRoutes.FindAsync(id);
            if (entity == null) return NotFound();

            var vm = new TransportFormVM
            {
                Id = entity.Id,
                From = entity.From,
                To = entity.To,
                RouteType = entity.RouteType,
                ScheduleText = entity.ScheduleText,
                Notes = entity.Notes
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TransportFormVM vm)
        {
            if (!IsAdmin()) return AdminGate();

            if (!ModelState.IsValid)
                return View(vm);

            var entity = await _db.TransportRoutes.FindAsync(vm.Id);
            if (entity == null) return NotFound();

            entity.From = vm.From;
            entity.To = vm.To;
            entity.RouteType = vm.RouteType;
            entity.ScheduleText = vm.ScheduleText;
            entity.Notes = vm.Notes;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return AdminGate();

            var entity = await _db.TransportRoutes.FindAsync(id);
            if (entity == null) return NotFound();

            _db.TransportRoutes.Remove(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}