namespace AuthDemo.Models
{
    public class Resource
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string FileUrl { get; set; } // Link to PDF, DOC, etc.
        public string FullName { get; set; }
        public string Role { get; set; }
    }
}
