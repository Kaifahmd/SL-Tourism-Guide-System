namespace SL_TourismGuide.ViewModels
{
    public class RecommendationResultVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string District { get; set; } = "";
        public string Category { get; set; } = "";
        public string? ImagePath { get; set; }
        public double Score { get; set; }
        public string Reason { get; set; } = "";
    }
}