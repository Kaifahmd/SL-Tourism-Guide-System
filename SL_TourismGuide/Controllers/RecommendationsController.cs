using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;
using SL_TourismGuide.ViewModels;

namespace SL_TourismGuide.Controllers
{
    public class RecommendationsController : Controller
    {
        private readonly AppDbContext _db;

        public RecommendationsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Districts = await _db.Attractions.Select(a => a.District).Distinct().OrderBy(x => x).ToListAsync();
            ViewBag.Categories = await _db.Attractions.Select(a => a.Category).Distinct().OrderBy(x => x).ToListAsync();
            return View(new RecommendationInputVM());
        }

        [HttpPost]
        public async Task<IActionResult> Results(RecommendationInputVM input)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Index");

            var lang = HttpContext.Session.GetString("Lang") ?? "en";

            var list = await _db.Attractions.ToListAsync();
            var ids = list.Select(a => a.Id).ToList();

            // optional: translated titles
            var translations = await _db.Translations
                .Where(t => t.EntityType == "Attraction" && ids.Contains(t.EntityId) && t.Lang == lang)
                .ToListAsync();
            var tMap = translations.ToDictionary(t => t.EntityId, t => t);

            var results = new List<RecommendationResultVM>();

            foreach (var a in list)
            {
                double score = 0;
                var reasons = new List<string>();

                // District (2)
                if (!string.IsNullOrWhiteSpace(input.District) && a.District == input.District)
                {
                    score += 2;
                    reasons.Add("Matches your district");
                }

                // Category (3)
                if (!string.IsNullOrWhiteSpace(input.Category) && a.Category == input.Category)
                {
                    score += 3;
                    reasons.Add("Matches your category");
                }

                // Budget (4)
                if (!string.IsNullOrWhiteSpace(a.CostLevel) &&
                    a.CostLevel.Equals(input.Budget, StringComparison.OrdinalIgnoreCase))
                {
                    score += 4;
                    reasons.Add("Fits your budget");
                }

                // Travel style (3)
                if (!string.IsNullOrWhiteSpace(a.TravelStyle) &&
                    a.TravelStyle.Equals(input.TravelStyle, StringComparison.OrdinalIgnoreCase))
                {
                    score += 3;
                    reasons.Add("Matches your travel style");
                }

                // Popularity (0.5 each point)
                score += (a.PopularityScore * 0.5);
                reasons.Add("Popularity considered");

                var title = tMap.ContainsKey(a.Id) && !string.IsNullOrWhiteSpace(tMap[a.Id].Title)
                    ? tMap[a.Id].Title!
                    : a.Name;

                results.Add(new RecommendationResultVM
                {
                    Id = a.Id,
                    Title = title,
                    District = a.District,
                    Category = a.Category,
                    ImagePath = a.ImagePath,
                    Score = Math.Round(score, 2),
                    Reason = string.Join(", ", reasons.Take(3))
                });
            }

            var top = results.OrderByDescending(r => r.Score).Take(5).ToList();
            ViewBag.Input = input;

            return View(top);
        }
    }
}