using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;
using SL_TourismGuide.ViewModels;
using SL_TourismGuide.ML;

namespace SL_TourismGuide.Controllers
{
    public class TransportController : Controller
    {
        private readonly AppDbContext _db;
        private readonly TransportMLService _mlService;

        public TransportController(AppDbContext db, TransportMLService mlService)
        {
            _db = db;
            _mlService = mlService;
        }

        // ================================
        // Existing Transport Routes Page
        // ================================
        public async Task<IActionResult> Index(string? from, string? to)
        {
            var lang = HttpContext.Session.GetString("Lang") ?? "en";

            var query = _db.TransportRoutes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(from))
                query = query.Where(r => r.From.Contains(from));

            if (!string.IsNullOrWhiteSpace(to))
                query = query.Where(r => r.To.Contains(to));

            var routes = await query
                .OrderBy(r => r.From)
                .ThenBy(r => r.To)
                .ToListAsync();

            var ids = routes.Select(r => r.Id).ToList();

            var translations = await _db.Translations
                .Where(t => t.EntityType == "Transport" &&
                            ids.Contains(t.EntityId) &&
                            t.Lang == lang)
                .ToListAsync();

            var tMap = translations.ToDictionary(t => t.EntityId, t => t);

            var model = routes.Select(r => new TransportListItemVM
            {
                Id = r.Id,
                From = r.From,
                To = r.To,
                RouteType = r.RouteType,
                ScheduleText = tMap.ContainsKey(r.Id) && !string.IsNullOrWhiteSpace(tMap[r.Id].Description)
                                ? tMap[r.Id].Description!
                                : r.ScheduleText,
                Notes = tMap.ContainsKey(r.Id) && !string.IsNullOrWhiteSpace(tMap[r.Id].Extra)
                                ? tMap[r.Id].Extra!
                                : r.Notes
            }).ToList();

            return View(model);
        }

        // ====================================
        // ML Prediction Page (NEW)
        // ====================================

        [HttpGet]
        public IActionResult Predict()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Predict(float distanceKm, float trafficLevel, float ticketCostLevel)
        {
            var (mode, timeMin) = _mlService.PredictAll(distanceKm, trafficLevel, ticketCostLevel);

            ViewBag.Distance = distanceKm;
            ViewBag.Traffic = trafficLevel;
            ViewBag.Cost = ticketCostLevel;

            ViewBag.PredictedMode = mode;
            ViewBag.EstimatedTime = Math.Round(timeMin); // minutes

            return View("PredictionResult");
        }
    }
}