using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;

namespace SL_TourismGuide.Controllers
{
    public class TripPlannerController : Controller
    {
        private readonly AppDbContext _db;

        public TripPlannerController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var attractions = await _db.Attractions
                .OrderBy(a => a.Name)
                .ToListAsync();

            return View(attractions);
        }

        [HttpPost]
        public IActionResult SaveSelection(List<int> selectedIds, double? startLat, double? startLon)
        {
            if (selectedIds == null || selectedIds.Count < 2)
            {
                TempData["Error"] = "Please select at least 2 attractions.";
                return RedirectToAction("Index");
            }

            HttpContext.Session.SetString("TripIds",
                string.Join(",", selectedIds));

            if (startLat.HasValue && startLon.HasValue)
            {
                HttpContext.Session.SetString("StartLat", startLat.Value.ToString());
                HttpContext.Session.SetString("StartLon", startLon.Value.ToString());
            }
            else
            {
                HttpContext.Session.Remove("StartLat");
                HttpContext.Session.Remove("StartLon");
            }

            HttpContext.Session.SetString("TripMode", "optimized");
            return RedirectToAction("Reorder");
        }
        public async Task<IActionResult> Reorder()
        {
            var idsString = HttpContext.Session.GetString("TripIds");

            if (string.IsNullOrEmpty(idsString))
                return RedirectToAction("Index");

            var ids = idsString.Split(',').Select(int.Parse).ToList();

            var attractions = await _db.Attractions
                .Where(a => ids.Contains(a.Id))
                .ToListAsync();

            return View(attractions);
        }

        [HttpPost]

    
        public IActionResult SaveReordered(string orderedIds)
        {
            if (string.IsNullOrEmpty(orderedIds))
                return RedirectToAction("Index");

            HttpContext.Session.SetString("TripIds", orderedIds);

        
            HttpContext.Session.SetString("TripMode", "custom");

            return RedirectToAction("Route");
        }
        public async Task<IActionResult> Route()
        {
            var idsString = HttpContext.Session.GetString("TripIds");
            if (string.IsNullOrEmpty(idsString))
                return RedirectToAction("Index");

            var ids = idsString.Split(',').Select(int.Parse).ToList();

            var attractions = await _db.Attractions
                .Where(a => ids.Contains(a.Id))
                .ToListAsync();

            var mode = HttpContext.Session.GetString("TripMode") ?? "optimized";

            // Start location values (optional)
            var startLatStr = HttpContext.Session.GetString("StartLat");
            var startLonStr = HttpContext.Session.GetString("StartLon");

            double? startLat = null;
            double? startLon = null;

            if (!string.IsNullOrEmpty(startLatStr) && !string.IsNullOrEmpty(startLonStr))
            {
                startLat = double.Parse(startLatStr);
                startLon = double.Parse(startLonStr);
            }

            List<Models.Attraction> finalRoute;

            if (mode == "custom")
            {
                // ✅ Force exact manual order
                finalRoute = ids.Select(id => attractions.First(a => a.Id == id)).ToList();
            }
            else
            {
                // ✅ Use optimized algorithm order
                finalRoute = OptimizeRoute(attractions, startLat, startLon);
            }

            var totalDistance = CalculateTotalDistance(finalRoute);

            ViewBag.TotalDistance = totalDistance;
            ViewBag.EstimatedTime = Math.Round(totalDistance / 40 * 60); // 40km/h approx

            // Optional: show mode on UI
            ViewBag.RouteMode = mode;

            return View(finalRoute);
        }

        // ---------- Simple Nearest Neighbor ----------
        private List<Models.Attraction> OptimizeRoute(
    List<Models.Attraction> list,
    double? startLat,
    double? startLon)
        {
            var result = new List<Models.Attraction>();
            var remaining = new List<Models.Attraction>(list);

            Models.Attraction current;

            if (startLat.HasValue && startLon.HasValue)
            {
                current = remaining
                    .OrderBy(a => Distance(startLat.Value, startLon.Value, a))
                    .First();
            }
            else
            {
                current = remaining.First();
            }

            result.Add(current);
            remaining.Remove(current);

            while (remaining.Any())
            {
                var nearest = remaining
                    .OrderBy(a => Distance(current, a))
                    .First();

                result.Add(nearest);
                remaining.Remove(nearest);
                current = nearest;
            }

            return result;
        }



        

        private double Distance(Models.Attraction a1, Models.Attraction a2)
        {
            return Distance(a1.Latitude, a1.Longitude, a2);
        }

        private double Distance(double lat, double lon, Models.Attraction a)
        {
            var latDiff = lat - a.Latitude;
            var lonDiff = lon - a.Longitude;
            return Math.Sqrt(latDiff * latDiff + lonDiff * lonDiff) * 111; // approx km
        }

        private double CalculateTotalDistance(List<Models.Attraction> route)
        {
            double total = 0;

            for (int i = 0; i < route.Count - 1; i++)
            {
                total += Distance(route[i], route[i + 1]);
            }

            return Math.Round(total, 2);
        }
    }
}