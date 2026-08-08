using SocialLinks.Models;

namespace SocialLinks.ViewModels
{
    public class ProfileViewModel
    {
        public User? User { get; set; }

        public List<Platform>? Platforms { get; set; }

        public List<PostViewModel>? Posts { get; set; }
    }
}