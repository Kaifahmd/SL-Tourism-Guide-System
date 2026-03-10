using System.ComponentModel.DataAnnotations;

namespace SL_TourismGuide.Models
{
    public class CulturalEvent
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(80)]
        public string District { get; set; } = string.Empty;

        // Keep simple for now (we can refine later)
        public DateTime EventDate { get; set; }

        [MaxLength(50)]
        public string? EventTimeText { get; set; } // e.g., "6.00 PM - 10.00 PM"

        [MaxLength(2000)]
        public string? Description { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        [MaxLength(300)]
        public string? ImagePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}