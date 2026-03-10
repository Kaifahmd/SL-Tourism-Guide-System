using System.ComponentModel.DataAnnotations;

namespace SL_TourismGuide.ViewModels
{
    public class TransportFormVM
    {
        public int? Id { get; set; }

        [Required, MaxLength(100)]
        public string From { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string To { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string RouteType { get; set; } = "Bus"; // Bus/Train

        [MaxLength(3000)]
        public string? ScheduleText { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}