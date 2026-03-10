using SL_TourismGuide.Data;
using SL_TourismGuide.Models;

namespace SL_TourismGuide.Services
{
    public static class TransportSeedService
    {
        public static void SeedFromCsv(AppDbContext db, IWebHostEnvironment env)
        {
            if (db.TransportRoutes.Any())
                return; // Already seeded

            var filePath = Path.Combine(env.WebRootPath,
                "data", "sri_lanka_transport_ml_dataset.csv");

            if (!File.Exists(filePath))
                return;

            var lines = File.ReadAllLines(filePath).Skip(1); // skip header

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                var route = new TransportRoute
                {
                    From = parts[0],
                    To = parts[1],
                    RouteType = parts[5], // BestMode
                    ScheduleText = $"Estimated Time: {parts[6]} minutes",
                    Notes = $"Distance: {parts[2]} km | Traffic: {parts[3]} | Cost Level: {parts[4]}"
                };

                db.TransportRoutes.Add(route);
            }

            db.SaveChanges();
        }
    }
}