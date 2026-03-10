using System.ComponentModel.DataAnnotations;

namespace SL_TourismGuide.Models
{
    public class Attraction
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(80)]
        public string District { get; set; } = string.Empty;

        [MaxLength(80)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? EntryFee { get; set; }

        // Google Maps coordinates
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        [MaxLength(300)]
        public string? ImagePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int PopularityScore { get; set; } = 3; // 1-5
        public string CostLevel { get; set; } = "Medium"; // Low/Medium/High
        public string TravelStyle { get; set; } = "Culture"; // Relax/Adventure/Culture/Family
    }
}