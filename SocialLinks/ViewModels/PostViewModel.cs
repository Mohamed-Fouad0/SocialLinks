using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SocialLinks.ViewModels
{
    public class PostViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Caption is required.")]
        [StringLength(150, ErrorMessage = "Caption can't exceed 150 characters.")]
        public string Caption { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(7200, ErrorMessage = "Description can't exceed 7200 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "URL is required.")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        public string Url { get; set; } = string.Empty;

        // Current Image
        public string? ImagePath { get; set; }

        // New Uploaded Image
        public IFormFile? ImageFile { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int UserId { get; set; }

        // User Information
        public string? UserName { get; set; }

        public string? UserBio { get; set; }

        public string? ProfileImagePath { get; set; }
    }
}