using System.ComponentModel.DataAnnotations;

namespace SocialLinks.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(50)]
        public string? UserName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [StringLength(100)]
        public string? Password { get; set; }
    }
}