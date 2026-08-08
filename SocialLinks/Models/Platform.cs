using System.ComponentModel.DataAnnotations;

namespace SocialLinks.Models
{
    public class Platform
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? Name { get; set; }

        [Required]
        [StringLength(100)]
        public string? Domain { get; set; }

        [Required]
        public string? IconPath { get; set; }

        public List<UserPlatform>? UserPlatforms { get; set; }
    }
}