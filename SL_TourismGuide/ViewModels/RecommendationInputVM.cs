using System.ComponentModel.DataAnnotations;

namespace SL_TourismGuide.ViewModels
{
    public class RecommendationInputVM
    {
        public string? District { get; set; }
        public string? Category { get; set; }

        [Required]
        public string Budget { get; set; } = "Medium";   // Low/Medium/High

        [Required]
        public string TravelStyle { get; set; } = "Culture"; // Relax/Adventure/Culture/Family
    }
}