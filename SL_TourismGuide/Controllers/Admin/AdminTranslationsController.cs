using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;
using SL_TourismGuide.Models;
using SL_TourismGuide.ViewModels;

namespace SL_TourismGuide.Controllers.Admin
{
    public class AdminTranslationsController : Controller
    {
        private readonly AppDbContext _db;

        public AdminTranslationsController(AppDbContext db)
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

            var list = await _db.Translations
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create(string? entityType = "Attraction")
        {
            if (!IsAdmin()) return AdminGate();

            var vm = await BuildVM(new TranslationFormVM { EntityType = entityType ?? "Attraction" });
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TranslationFormVM vm)
        {
            if (!IsAdmin()) return AdminGate();

            if (!ModelState.IsValid)
                return View(await BuildVM(vm));

            // Prevent duplicates (unique index already exists, but we show a friendly message)
            var exists = await _db.Translations.AnyAsync(t =>
                t.EntityType == vm.EntityType &&
                t.EntityId == vm.EntityId &&
                t.Lang == vm.Lang);

            if (exists)
            {
                ModelState.AddModelError("", "Translation already exists for this item and language.");
                return View(await BuildVM(vm));
            }

            var entity = new Translation
            {
                EntityType = vm.EntityType,
                EntityId = vm.EntityId,
                Lang = vm.Lang,
                Title = vm.Title,
                Description = vm.Description,
                Extra = vm.Extra
            };

            _db.Translations.Add(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return AdminGate();

            var entity = await _db.Translations.FindAsync(id);
            if (entity == null) return NotFound();

            var vm = new TranslationFormVM
            {
                Id = entity.Id,
                EntityType = entity.EntityType,
                EntityId = entity.EntityId,
                Lang = entity.Lang,
                Title = entity.Title,
                Description = entity.Description,
                Extra = entity.Extra
            };

            return View(await BuildVM(vm));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TranslationFormVM vm)
        {
            if (!IsAdmin()) return AdminGate();

            if (!ModelState.IsValid)
                return View(await BuildVM(vm));

            var entity = await _db.Translations.FindAsync(vm.Id);
            if (entity == null) return NotFound();

            // If admin changes entity/lang, check duplicates
            var duplicate = await _db.Translations.AnyAsync(t =>
                t.Id != vm.Id &&
                t.EntityType == vm.EntityType &&
                t.EntityId == vm.EntityId &&
                t.Lang == vm.Lang);

            if (duplicate)
            {
                ModelState.AddModelError("", "Another translation already exists for this item and language.");
                return View(await BuildVM(vm));
            }

            entity.EntityType = vm.EntityType;
            entity.EntityId = vm.EntityId;
            entity.Lang = vm.Lang;
            entity.Title = vm.Title;
            entity.Description = vm.Description;
            entity.Extra = vm.Extra;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return AdminGate();

            var entity = await _db.Translations.FindAsync(id);
            if (entity == null) return NotFound();

            _db.Translations.Remove(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ---------- helpers ----------
        private async Task<TranslationFormVM> BuildVM(TranslationFormVM vm)
        {
            vm.EntityTypeOptions = new List<SelectListItem>
            {
                new("Attraction", "Attraction"),
                new("Event", "Event"),
                new("Transport", "Transport"),
            };

            vm.LanguageOptions = new List<SelectListItem>
            {
                new("English (en)", "en"),
                new("Sinhala (si)", "si"),
                new("Tamil (ta)", "ta"),
            };

            vm.EntityOptions = await GetEntities(vm.EntityType, vm.EntityId);

            return vm;
        }

        private async Task<List<SelectListItem>> GetEntities(string entityType, int selectedId)
        {
            if (entityType == "Attraction")
            {
                return await _db.Attractions
                    .OrderBy(a => a.Name)
                    .Select(a => new SelectListItem(a.Name, a.Id.ToString(), a.Id == selectedId))
                    .ToListAsync();
            }

            if (entityType == "Event")
            {
                return await _db.CulturalEvents
                    .OrderBy(e => e.Name)
                    .Select(e => new SelectListItem(e.Name, e.Id.ToString(), e.Id == selectedId))
                    .ToListAsync();
            }

            // Transport
            return await _db.TransportRoutes
                .OrderBy(r => r.From).ThenBy(r => r.To)
                .Select(r => new SelectListItem($"{r.From} → {r.To} ({r.RouteType})", r.Id.ToString(), r.Id == selectedId))
                .ToListAsync();
        }
        [HttpGet]
        public async Task<IActionResult> GetEntities(string entityType)
        {
            if (!IsAdmin()) return Unauthorized();

            entityType ??= "Attraction";

            if (entityType == "Attraction")
            {
                var data = await _db.Attractions
                    .OrderBy(a => a.Name)
                    .Select(a => new { id = a.Id, text = a.Name })
                    .ToListAsync();

                return Json(data);
            }

            if (entityType == "Event")
            {
                var data = await _db.CulturalEvents
                    .OrderBy(e => e.Name)
                    .Select(e => new { id = e.Id, text = e.Name })
                    .ToListAsync();

                return Json(data);
            }

            // Transport
            var routes = await _db.TransportRoutes
                .OrderBy(r => r.From).ThenBy(r => r.To)
                .Select(r => new { id = r.Id, text = r.From + " → " + r.To + " (" + r.RouteType + ")" })
                .ToListAsync();

            return Json(routes);
        }
    }
}