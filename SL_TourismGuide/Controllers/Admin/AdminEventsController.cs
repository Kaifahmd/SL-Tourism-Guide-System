using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Data;
using SL_TourismGuide.Models;
using SL_TourismGuide.ViewModels;

namespace SL_TourismGuide.Controllers.Admin
{
    public class AdminEventsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public AdminEventsController(AppDbContext db, IWebHostEnvironment env)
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

            var eventsList = await _db.CulturalEvents
                .OrderByDescending(e => e.EventDate)
                .ToListAsync();

            return View(eventsList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin()) return AdminGate();
            return View(new EventFormVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventFormVM vm)
        {
            if (!IsAdmin()) return AdminGate();

            if (!ModelState.IsValid)
                return View(vm);

            var imagePath = await SaveImage(vm.ImageFile);

            var entity = new CulturalEvent
            {
                Name = vm.Name,
                District = vm.District,
                EventDate = vm.EventDate,
                EventTimeText = vm.EventTimeText,
                Description = vm.Description,
                Latitude = vm.Latitude,
                Longitude = vm.Longitude,
                ImagePath = imagePath
            };

            _db.CulturalEvents.Add(entity);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return AdminGate();

            var entity = await _db.CulturalEvents.FindAsync(id);
            if (entity == null) return NotFound();

            var vm = new EventFormVM
            {
                Id = entity.Id,
                Name = entity.Name,
                District = entity.District,
                EventDate = entity.EventDate,
                EventTimeText = entity.EventTimeText,
                Description = entity.Description,
                Latitude = entity.Latitude,
                Longitude = entity.Longitude,
                ExistingImagePath = entity.ImagePath
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EventFormVM vm)
        {
            if (!IsAdmin()) return AdminGate();

            if (!ModelState.IsValid)
                return View(vm);

            var entity = await _db.CulturalEvents.FindAsync(vm.Id);
            if (entity == null) return NotFound();

            entity.Name = vm.Name;
            entity.District = vm.District;
            entity.EventDate = vm.EventDate;
            entity.EventTimeText = vm.EventTimeText;
            entity.Description = vm.Description;
            entity.Latitude = vm.Latitude;
            entity.Longitude = vm.Longitude;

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

            var entity = await _db.CulturalEvents.FindAsync(id);
            if (entity == null) return NotFound();

            DeleteImage(entity.ImagePath);

            _db.CulturalEvents.Remove(entity);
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

            var relative = imagePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
            var fullPath = Path.Combine(_env.WebRootPath, relative);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}