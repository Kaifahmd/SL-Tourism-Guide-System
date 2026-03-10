using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SL_TourismGuide.ViewModels
{
    public class TranslationFormVM
    {
        public int? Id { get; set; }

        [Required]
        public string EntityType { get; set; } = "Attraction"; // Attraction/Event/Transport

        [Required]
        public int EntityId { get; set; }

        [Required, MaxLength(2)]
        public string Lang { get; set; } = "en"; // en/si/ta

        [MaxLength(150)]
        public string? Title { get; set; }

        [MaxLength(3000)]
        public string? Description { get; set; }

        [MaxLength(1000)]
        public string? Extra { get; set; }

        // For dropdowns
        public List<SelectListItem> EntityTypeOptions { get; set; } = new();
        public List<SelectListItem> LanguageOptions { get; set; } = new();
        public List<SelectListItem> EntityOptions { get; set; } = new();
    }
}