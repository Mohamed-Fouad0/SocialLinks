using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialLinks.Data;
using SocialLinks.Models;
using SocialLinks.ViewModels;
using Microsoft.AspNetCore.Hosting;

namespace SocialLinks.Controllers
{
    public class PostController : Controller
    {
        private readonly SocialLinksContext _context;
        private readonly IWebHostEnvironment _environment;

        public PostController(
            SocialLinksContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        
        //==================================================
        // Create
        //==================================================

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PostViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            string? imagePath = null;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                string extension = Path.GetExtension(model.ImageFile.FileName);

                string fileName = Guid.NewGuid() + extension;

                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "posts");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fullPath = Path.Combine(folder, fileName);

                using (FileStream stream = new FileStream(fullPath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                imagePath = "/posts/" + fileName;
            }

            Post post = new Post
            {
                Caption = model.Caption,
                Description = model.Description,
                Url = model.Url,
                ImagePath = imagePath,
                UserId = userId.Value
            };

            _context.Posts.Add(post);

            _context.SaveChanges();

            return RedirectToAction("Index", "Profile");
        }
        //==================================================
        // Details
        //==================================================

        public IActionResult Details(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            Post? post = _context.Posts.Include(p => p.User).SingleOrDefault(p => p.Id == id);

            if (post == null)
                return NotFound();

            if (post.UserId != userId)
                return Forbid();

            PostViewModel model = new PostViewModel
            {
                Id = post.Id,
                UserName = post.User.UserName,
                UserBio = post.User.Bio,
                ProfileImagePath = post.User.ProfileImagePath,
                Caption = post.Caption,
                Description = post.Description,
                Url = post.Url,
                ImagePath = post.ImagePath,
                IsActive = post.IsActive,
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt,
                UserId = post.UserId
            };

            return View(model);
        }

        //==================================================
        // Edit (GET)
        //==================================================

        [HttpGet]
        public IActionResult Edit(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            Post? post = _context.Posts
                .SingleOrDefault(p => p.Id == id);

            if (post == null)
                return NotFound();

            if (post.UserId != userId)
                return Forbid();

            PostViewModel model = new PostViewModel
            {
                Id = post.Id,
                Caption = post.Caption,
                Description = post.Description,
                Url = post.Url,
                ImagePath = post.ImagePath
            };

            return View(model);
        }

        //==================================================
        // Edit (POST)
        //==================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PostViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            Post? post = _context.Posts
                .SingleOrDefault(p => p.Id == model.Id);

            if (post == null)
                return NotFound();

            if (post.UserId != userId)
                return Forbid();

            post.Caption = model.Caption;
            post.Description = model.Description;
            post.Url = model.Url;
            post.UpdatedAt = DateTime.Now;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                // حذف الصورة القديمة
                if (!string.IsNullOrWhiteSpace(post.ImagePath))
                {
                    string oldImage = Path.Combine(
                        _environment.WebRootPath,
                        post.ImagePath.TrimStart('/'));

                    if (System.IO.File.Exists(oldImage))
                    {
                        System.IO.File.Delete(oldImage);
                    }
                }

                // رفع الصورة الجديدة
                string extension = Path.GetExtension(model.ImageFile.FileName);

                string fileName = Guid.NewGuid() + extension;

                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "posts");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fullPath = Path.Combine(folder, fileName);

                using (FileStream stream = new FileStream(fullPath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }

                post.ImagePath = "/posts/" + fileName;
            }

            _context.SaveChanges();

            return RedirectToAction("Index", "Profile");
        }        
        //==================================================
        // Hide / Show
        //==================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            Post? post = _context.Posts
                .Include(p => p.User)
                .SingleOrDefault(p => p.Id == id);

            if (post == null)
                return NotFound();

            if (post.UserId != userId)
                return Forbid();

            post.IsActive = !post.IsActive;
            post.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            return RedirectToAction(
                "User",
                "Public",
                new { username = post.User.UserName });
        }
        //==================================================
        // Delete (GET)
        //==================================================

        [HttpGet]
        public IActionResult Delete(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            Post? post = _context.Posts
                .SingleOrDefault(p => p.Id == id);

            if (post == null)
                return NotFound();

            if (post.UserId != userId)
                return Forbid();

            PostViewModel model = new PostViewModel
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
            };

            return View(model);
        }

        //==================================================
        // Delete (POST)
        //==================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            Post? post = _context.Posts
                .SingleOrDefault(p => p.Id == id);

            if (post == null)
                return NotFound();

            if (post.UserId != userId)
                return Forbid();

            // حذف الصورة من الجهاز
            if (!string.IsNullOrWhiteSpace(post.ImagePath))
            {
                string image = Path.Combine(
                    _environment.WebRootPath,
                    post.ImagePath.TrimStart('/'));

                if (System.IO.File.Exists(image))
                {
                    System.IO.File.Delete(image);
                }
            }

            _context.Posts.Remove(post);

            _context.SaveChanges();

            return RedirectToAction("Index", "Profile");
        }
    }
}