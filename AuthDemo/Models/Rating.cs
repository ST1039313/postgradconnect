namespace PostgradConnect.Models
{
    public class Rating
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string ConsultantName { get; set; }
        public int Stars { get; set; }
        public string Comments { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
