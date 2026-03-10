using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;

namespace SL_TourismGuide.Controllers
{
    public class AttractionsController : Controller
    {
        private readonly AppDbContext _db;

        public AttractionsController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? search, string? district)
        {
            var lang = HttpContext.Session.GetString("Lang") ?? "en";

            var query = _db.Attractions.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(a => a.Name.Contains(search));

            if (!string.IsNullOrWhiteSpace(district))
                query = query.Where(a => a.District == district);

            // Load base attraction list
            var attractions = await query
                .OrderBy(a => a.Name)
                .ToListAsync();

            // Load translations for current lang (only for these attraction IDs)
            var ids = attractions.Select(a => a.Id).ToList();

            var translations = await _db.Translations
                .Where(t => t.EntityType == "Attraction" && ids.Contains(t.EntityId) && t.Lang == lang)
                .ToListAsync();

            var tMap = translations.ToDictionary(t => t.EntityId, t => t);

            // Build view model
            var model = attractions.Select(a => new SL_TourismGuide.ViewModels.AttractionListItemVM
            {
                Id = a.Id,
                Title = tMap.ContainsKey(a.Id) && !string.IsNullOrWhiteSpace(tMap[a.Id].Title)
                    ? tMap[a.Id].Title!
                    : a.Name,
                District = a.District,
                Category = a.Category,
                ImagePath = a.ImagePath
            }).ToList();

            ViewBag.Districts = await _db.Attractions
                .Select(a => a.District)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var attraction = await _db.Attractions
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attraction == null)
                return NotFound();

            var lang = HttpContext.Session.GetString("Lang") ?? "en";

            var translation = await _db.Translations
                .FirstOrDefaultAsync(t =>
                    t.EntityType == "Attraction" &&
                    t.EntityId == id &&
                    t.Lang == lang);

            ViewBag.TranslatedTitle = translation?.Title;
            ViewBag.TranslatedDescription = translation?.Description;
            ViewBag.TranslatedExtra = translation?.Extra;

            return View(attraction);
        }
    }
}