namespace AuthDemo.Models
{
    public class StudentDashboardViewModel
    {
        public int ProgressPercentage { get; set; } // 0 to 100
        public string CurrentStatus { get; set; }
        public List<Step> Steps { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string? FeedbackText { get; internal set; }
        public string? FeedbackFileName { get; internal set; }
    }

    public class Step
    {
        public string Name { get; set; }
        public bool IsCurrent { get; set; }
    }
}
