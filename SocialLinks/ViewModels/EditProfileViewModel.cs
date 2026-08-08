using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SocialLinks.ViewModels
{
    public class EditProfileViewModel
    {
        [Required]
        [StringLength(50)]
        public string UserName { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Bio { get; set; }

        public string? CurrentProfileImage { get; set; }

        public IFormFile? ProfileImage { get; set; }
    }
}