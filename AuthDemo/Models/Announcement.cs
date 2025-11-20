namespace AuthDemo.Models
{
    public class Announcement
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime DateSent { get; set; } = DateTime.Now;
    }
}
