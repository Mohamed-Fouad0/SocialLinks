using System.ComponentModel.DataAnnotations;

namespace SocialLinks.ViewModels
{
    public class AddPlatformViewModel
    {
        public int PlatformId { get; set; }

        public string PlatformName { get; set; } = string.Empty;

        [Required]
        [Url]
        [Display(Name = "Platform URL")]
        public string Url { get; set; } = string.Empty;

        // false = Add ,  true = Edit
        public bool IsEdit { get; set; }
        public int Id { get; set; }
    }
}