using SocialLinks.Models;

namespace SocialLinks.ViewModels
{
    public class HomeViewModel
    {
        public List<User> Users { get; set; } = new();
        public User? CurrentUser { get; set; } // if he login
        public List<PostViewModel> Posts { get; set; } = new();
    }
}