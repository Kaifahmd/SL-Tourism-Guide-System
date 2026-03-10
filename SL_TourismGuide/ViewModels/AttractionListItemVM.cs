namespace SL_TourismGuide.ViewModels
{
    public class AttractionListItemVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
    }
}