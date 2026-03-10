using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SL_TourismGuide.ViewModels
{
    public class EventFormVM
    {
        public int? Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(80)]
        public string District { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; } = DateTime.Today;

        [MaxLength(50)]
        public string? EventTimeText { get; set; }  // "6.00 PM - 10.00 PM"

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Range(-180, 180)]
        public double Longitude { get; set; }

        public IFormFile? ImageFile { get; set; }

        public string? ExistingImagePath { get; set; }
    }
}