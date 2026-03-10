using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SL_TourismGuide.ViewModels
{
    public class AttractionFormVM
    {
        public int? Id { get; set; }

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

        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Range(-180, 180)]
        public double Longitude { get; set; }

        public IFormFile? ImageFile { get; set; }

        public string? ExistingImagePath { get; set; }
        public int PopularityScore { get; set; } = 3;
        public string CostLevel { get; set; } = "Medium";
        public string TravelStyle { get; set; } = "Culture";
    }
}