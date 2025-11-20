using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PostgradConnect.Models
{
    public class feedback
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string StudentName { get; set; } = string.Empty;


        // New fields for consultant feedback
        public string? Feedback { get; set; }

        public string? FeedbackFileName { get; set; }

        [NotMapped]
        public IFormFile? FeedbackFile { get; set; } // For upload only

        public string? FileName { get; set; }

        [Display(Name = "Additional Notes")]
        public string? Notes { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
