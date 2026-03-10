using System.ComponentModel.DataAnnotations;

namespace SL_TourismGuide.Models
{
    public class Translation
    {
        public int Id { get; set; }

        [Required, MaxLength(30)]
        public string EntityType { get; set; } = string.Empty; // "Attraction" / "Event" / "Transport"

        public int EntityId { get; set; }

        [Required, MaxLength(2)]
        public string Lang { get; set; } = "en"; // en / si / ta

        [MaxLength(150)]
        public string? Title { get; set; }

        [MaxLength(3000)]
        public string? Description { get; set; }

        [MaxLength(1000)]
        public string? Extra { get; set; } // optional: fee text / time text translations etc.
    }
}