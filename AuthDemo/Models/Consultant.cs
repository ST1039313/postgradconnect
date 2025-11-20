using AuthDemo.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AuthDemo.Models
{
    public class Consultant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string? Department { get; set; }

        // Navigation property: one consultant can handle many requests
        public ICollection<ServiceRequest>? ServiceRequests { get; set; }
    }
}

