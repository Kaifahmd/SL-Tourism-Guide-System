using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;

namespace SL_TourismGuide.Controllers
{
    [Route("api/chat")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ChatController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("ask")]
        public async Task<IActionResult> Ask(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return Ok("Please type something.");

            var text = message.ToLower();

            var query = _db.Attractions.AsQueryable();

            // Simple intelligent filtering
            if (text.Contains("kandy"))
                query = query.Where(a => a.District.ToLower().Contains("kandy"));

            if (text.Contains("colombo"))
                query = query.Where(a => a.District.ToLower().Contains("colombo"));

            if (text.Contains("galle"))
                query = query.Where(a => a.District.ToLower().Contains("galle"));

            if (text.Contains("beach"))
                query = query.Where(a => a.Category.ToLower().Contains("beach"));

            if (text.Contains("waterfall"))
                query = query.Where(a => a.Category.ToLower().Contains("waterfall"));

            if (text.Contains("temple"))
                query = query.Where(a => a.Category.ToLower().Contains("temple"));

            if (text.Contains("low budget") || text.Contains("cheap"))
                query = query.Where(a => a.CostLevel == "Low");

            if (text.Contains("adventure"))
                query = query.Where(a => a.TravelStyle == "Adventure");

            var results = await query
                .OrderByDescending(a => a.PopularityScore)
                .Take(3)
                .ToListAsync();

            if (!results.Any())
                return Ok("I couldn't find matching places. Try different keywords.");

            var response = "<b>Here are some suggestions:</b><br/>";

            foreach (var a in results)
            {
                response += $"• <a href='/Attractions/Details/{a.Id}'>{a.Name}</a><br/>";
            }

            return Ok(response);
        }
    }
}