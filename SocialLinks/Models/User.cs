using System.ComponentModel.DataAnnotations;

namespace SocialLinks.Models
{
    public class User
    {
        public int Id { get; set; }

        public string? ProfileImagePath { get; set; }
        [Required(ErrorMessage = "User Name is required.")]
        [StringLength(50, ErrorMessage = "User Name cannot exceed 50 characters.")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6 , ErrorMessage = "Password cannot exceed 100 characters. and its Minimum Lenth is 6 Characters")]
        public string? Password { get; set; }

        [StringLength(250)]
        public string? Bio { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<UserPlatform>? UserPlatforms { get; set; }

        public ICollection<Post> Posts { get; set; } = new List<Post>();

    }
}