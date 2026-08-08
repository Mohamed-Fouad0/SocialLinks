using System.ComponentModel.DataAnnotations;

namespace SocialLinks.Models
{
    public class Post
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Caption { get; set; } = string.Empty;

        [Required]
        [StringLength(7200)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Url]
        public string Url { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        // Foreign Key
        public int UserId { get; set; }

        // Navigation Property
        public User User { get; set; } = null!;
    }
}