namespace SocialLinks.ViewModels
{
    public class PlatformRowViewModel
    {
        public int PlatformId { get; set; }

        public string PlatformName { get; set; } = string.Empty;

        public string IconPath { get; set; } = string.Empty;

        public int? UserPlatformId { get; set; }

        public string? Url { get; set; }

        public bool IsAdded => UserPlatformId != null;
    }
}