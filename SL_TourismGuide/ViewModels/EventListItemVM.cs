namespace SL_TourismGuide.ViewModels
{
    public class EventListItemVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public DateTime EventDate { get; set; }
        public string District { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
    }
}