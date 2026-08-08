using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialLinks.Data;
using SocialLinks.Models;
using SocialLinks.ViewModels;
using System.Diagnostics;

namespace SocialLinks.Controllers
{
    public class HomeController : Controller
    {
        private readonly SocialLinksContext _context;

        public HomeController(SocialLinksContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");

            User? currentUser = null;

            if (currentUserId != null)
            {
                currentUser = _context.Users
                    .SingleOrDefault(u => u.Id == currentUserId);
            }
            HomeViewModel model = new HomeViewModel
            {
                CurrentUser = currentUser,
                Users = _context.Users
                    .Include(u => u.UserPlatforms)
                    .ThenInclude(up => up.Platform)
                    .ToList(),

                Posts = _context.Posts
                    .Where(p => p.IsActive)
                    .Include(p => p.User)
                    .OrderByDescending(p => p.CreatedAt)
                    .Select(p => new PostViewModel
                    {
                        Id = p.Id,
                        Caption = p.Caption,
                        Description = p.Description,
                        Url = p.Url,
                        ImagePath = p.ImagePath,
                        CreatedAt = p.CreatedAt,
                        UpdatedAt = p.UpdatedAt,
                        IsActive = p.IsActive,
                        UserId = p.UserId,
                    
                        UserName = p.User.UserName,
                        UserBio = p.User.Bio,
                        ProfileImagePath = p.User.ProfileImagePath
                    })
                    .ToList()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}