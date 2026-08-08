using System.ComponentModel.DataAnnotations;

namespace SocialLinks.Models
{
    public class UserPlatform
    {
        public int Id { get; set; }

        [Required]
        [Url]
        public string? Url { get; set; }

        public int UserId { get; set; }

        public int PlatformId { get; set; }

        public User? User { get; set; }

        public Platform? Platform { get; set; }
    }
}