using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialLinks.Data;
using SocialLinks.Models;
using SocialLinks.ViewModels;

namespace SocialLinks.Controllers
{
    public class PublicController : Controller
    {
        private readonly SocialLinksContext _context;

        public PublicController(SocialLinksContext context)
        {
            _context = context;
        }

        // ====================== Public Profile ======================

        [HttpGet]
        public IActionResult User(string username)
        {
            User? user = _context.Users
                .Include(u => u.UserPlatforms)
                    .ThenInclude(up => up.Platform)
                .Include(u => u.Posts)
                .SingleOrDefault(u => u.UserName == username);

            if (user == null)
                return NotFound();

            int? currentUserId = HttpContext.Session.GetInt32("UserId");

            bool isOwner =
                currentUserId != null &&
                currentUserId == user.Id;

            List<PostViewModel> posts = user.Posts
                .Where(p => isOwner || p.IsActive)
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
                    UserId = p.UserId
                })
                .ToList();

            ProfileViewModel model = new ProfileViewModel
            {
                User = user,
                Platforms = _context.Platforms.ToList(),
                Posts = posts
            };


            return View(model);
        }

        // ====================== Single Post ======================

        [HttpGet]
        public IActionResult Post(string username, int postId)
        {
            Post? post = _context.Posts

                .Include(p => p.User)
                    .ThenInclude(u => u.UserPlatforms)
                        .ThenInclude(up => up.Platform)

                .SingleOrDefault(p =>
                    p.Id == postId &&
                    p.User.UserName == username);

            if (post == null)
                return NotFound();

            int? currentUserId = HttpContext.Session.GetInt32("UserId");

            bool isOwner =
                currentUserId != null &&
                currentUserId == post.UserId;

            if (!post.IsActive && !isOwner)
                return NotFound();

            ProfileViewModel model = new ProfileViewModel
            {
                User = post.User,

                Posts = new List<PostViewModel>
                {
                    new PostViewModel
                    {
                        Id = post.Id,
                        Caption = post.Caption,
                        Description = post.Description,
                        Url = post.Url,
                        ImagePath = post.ImagePath,
                        CreatedAt = post.CreatedAt,
                        UpdatedAt = post.UpdatedAt,
                        IsActive = post.IsActive,
                        UserId = post.UserId
                    }
                }
            };

            return View(model);
        }

        // ====================== Search User ======================

        [HttpGet]
        public IActionResult Search(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return RedirectToAction("Index", "Home");

            User? user = _context.Users
                .SingleOrDefault(u => u.UserName == username);

            if (user == null)
            {
                TempData["SearchError"] = $"User '{username}' was not found.";

                return RedirectToAction("Index", "Home");
            }

            return RedirectToAction(nameof(User), new
            {
                username = user.UserName
            });
        }








    }
}