namespace SL_TourismGuide.ViewModels
{
    public class TransportListItemVM
    {
        public int Id { get; set; }

        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;

        public string RouteType { get; set; } = string.Empty;

        public string? ScheduleText { get; set; }
        public string? Notes { get; set; }
    }
}