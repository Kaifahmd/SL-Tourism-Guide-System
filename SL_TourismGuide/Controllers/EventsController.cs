using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;
using SL_TourismGuide.ViewModels;

namespace SL_TourismGuide.Controllers
{
    public class EventsController : Controller
    {
        private readonly AppDbContext _db;

        public EventsController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var lang = HttpContext.Session.GetString("Lang") ?? "en";

            var events = await _db.CulturalEvents
                .OrderBy(e => e.EventDate)
                .ToListAsync();

            var ids = events.Select(e => e.Id).ToList();

            var translations = await _db.Translations
                .Where(t => t.EntityType == "Event" &&
                            ids.Contains(t.EntityId) &&
                            t.Lang == lang)
                .ToListAsync();

            var tMap = translations.ToDictionary(t => t.EntityId, t => t);

            var model = events.Select(e => new EventListItemVM
            {
                Id = e.Id,
                Title = tMap.ContainsKey(e.Id) && !string.IsNullOrWhiteSpace(tMap[e.Id].Title)
                        ? tMap[e.Id].Title!
                        : e.Name,
                EventDate = e.EventDate,
                District = e.District,
                ImagePath = e.ImagePath
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ev = await _db.CulturalEvents.FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null) return NotFound();

            var lang = HttpContext.Session.GetString("Lang") ?? "en";

            var translation = await _db.Translations
                .FirstOrDefaultAsync(t =>
                    t.EntityType == "Event" &&
                    t.EntityId == id &&
                    t.Lang == lang);

            ViewBag.TranslatedTitle = translation?.Title;
            ViewBag.TranslatedDescription = translation?.Description;
            ViewBag.TranslatedExtra = translation?.Extra;

            return View(ev);
        }
    }
}