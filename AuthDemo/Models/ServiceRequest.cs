using AuthDemo.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace AuthDemo.Models
{
    public class ServiceRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        public string ServiceType { get; set; } = string.Empty;

        [Required]
        public string Urgency { get; set; } = string.Empty;

        public string Status { get; set; } = "Submitted";

        [Display(Name = "File Attachment")]
        public string? FileName { get; set; }

        [Display(Name = "Additional Notes")]
        public string? Notes { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign key for Consultant
        public int? ConsultantId { get; set; }

        [ForeignKey("ConsultantId")]
        public Consultant? Consultant { get; set; }

        // New fields for consultant feedback
        public string? Feedback { get; set; }

        public string? FeedbackFileName { get; set; }

        [NotMapped]
        public IFormFile? FeedbackFile { get; set; } // For upload only
    }


    // Models/RequestStage.cs
    public enum RequestStage
    {
        Submitted = 0,            // initial (25%)
        Assigned = 1,             // admin assigned consultant (50%)
        DownloadedByConsultant = 2, // consultant downloaded (75%)
        FeedbackSubmitted = 3     // consultant submitted feedback (100%)
    }



}

