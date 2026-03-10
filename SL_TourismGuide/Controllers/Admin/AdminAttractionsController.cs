using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;
using SL_TourismGuide.Models;
using SL_TourismGuide.ViewModels;

namespace SL_TourismGuide.Controllers.Admin
{
    public class AdminAttractionsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public AdminAttractionsController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        private bool IsAdmin()
            => HttpContext.Session.GetString("IsAdminLoggedIn") == "true";

        private IActionResult AdminGate()
            => RedirectToAction("Login", "AdminAccount");

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return AdminGate();

            var attractions = await _db.Attractions
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(attractions);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin()) return AdminGate();
            return View(new AttractionFormVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AttractionFormVM vm)
        {
            if (!IsAdmin()) return AdminGate();

            if (!ModelState.IsValid)
                return View(vm);

            var imagePath = await SaveImage(vm.ImageFile);

            var entity = new Attraction
            {
                Name = vm.Name,
                District = vm.District,
                Category = vm.Category,
                Description = vm.Description,
                EntryFee = vm.EntryFee,
                Latitude = vm.Latitude,
                Longitude = vm.Longitude,
                ImagePath = imagePath,
                PopularityScore = vm.PopularityScore,
                CostLevel = vm.CostLevel,
                TravelStyle = vm.TravelStyle,
            };

            _db.Attractions.Add(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return AdminGate();

            var entity = await _db.Attractions.FindAsync(id);
            if (entity == null) return NotFound();

            var vm = new AttractionFormVM
            {
                Id = entity.Id,
                Name = entity.Name,
                District = entity.District,
                Category = entity.Category,
                Description = entity.Description,
                EntryFee = entity.EntryFee,
                Latitude = entity.Latitude,
                Longitude = entity.Longitude,
                ExistingImagePath = entity.ImagePath,
                PopularityScore = entity.PopularityScore,
                CostLevel = entity.CostLevel,
                TravelStyle = entity.TravelStyle,

            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AttractionFormVM vm)
        {
            if (!IsAdmin()) return AdminGate();

            if (!ModelState.IsValid)
                return View(vm);

            var entity = await _db.Attractions.FindAsync(vm.Id);
            if (entity == null) return NotFound();

            // Update fields
            entity.Name = vm.Name;
            entity.District = vm.District;
            entity.Category = vm.Category;
            entity.Description = vm.Description;
            entity.EntryFee = vm.EntryFee;
            entity.Latitude = vm.Latitude;
            entity.Longitude = vm.Longitude;
            entity.PopularityScore = vm.PopularityScore;
            entity.CostLevel = vm.CostLevel;
            entity.TravelStyle = vm.TravelStyle;

            // If new image uploaded, replace
            if (vm.ImageFile != null)
            {
                DeleteImage(entity.ImagePath);
                entity.ImagePath = await SaveImage(vm.ImageFile);
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return AdminGate();

            var entity = await _db.Attractions.FindAsync(id);
            if (entity == null) return NotFound();

            DeleteImage(entity.ImagePath);

            _db.Attractions.Remove(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ---------- Helpers ----------
        private async Task<string?> SaveImage(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var ext = Path.GetExtension(file.FileName);
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowed.Contains(ext.ToLower()))
                return null;

            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return "/uploads/" + fileName;
        }

        private void DeleteImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath)) return;

            // imagePath stored like "/uploads/abc.png"
            var relative = imagePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
            var fullPath = Path.Combine(_env.WebRootPath, relative);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}