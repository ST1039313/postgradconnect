// Models/ResourceViewModel.cs
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AuthDemo.Models
{
    public class ResourceViewModel
    {
        [Required]
        public string Title { get; set; } = default!;

        public string Description { get; set; } = string.Empty;

        [Required]
        public IFormFile? File { get; set; }

        [Required]
        public string FullName { get; set; } = default!;

        [Required]
        public string Role { get; set; } = default!;
    }
}

