using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialLinks.Data;
using SocialLinks.Models;
using SocialLinks.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
namespace SocialLinks.Controllers
{
    public class ProfileController : Controller
    {
        private readonly SocialLinksContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProfileController(
            SocialLinksContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            User? user = _context.Users
                .Include(u => u.UserPlatforms)
                .ThenInclude(up => up.Platform)
                .Include(u => u.Posts)
                .SingleOrDefault(u => u.Id == userId);

            if (user == null)
                return RedirectToAction("Login", "Account");

            ProfileViewModel model = new ProfileViewModel
            {
                User = user,
                Platforms = _context.Platforms.ToList(),

                Posts = user.Posts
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
        .ToList()
            };

            return View(model);
        }


        // ====================== EditPlatform (POST) ======================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPlatform(AddPlatformViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                Platform? platform = _context.Platforms
                    .SingleOrDefault(p => p.Id == model.PlatformId);

                model.PlatformName = platform?.Name ?? "";
                model.IsEdit = true;

                return View("AddPlatform", model);
            }

            UserPlatform? userPlatform = _context.UserPlatforms
                        .SingleOrDefault(up =>
                            up.UserId == userId &&
                            up.Id == model.Id);

            if (userPlatform == null)
                return NotFound();

            userPlatform.Url = model.Url;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // ====================== DeletePlatform Post ======================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePlatform(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            UserPlatform? userPlatform = _context.UserPlatforms
                .SingleOrDefault(up =>
                    up.Id == id &&
                    up.UserId == userId);

            if (userPlatform == null)
                return RedirectToAction(nameof(Platforms));

            _context.UserPlatforms.Remove(userPlatform);

            _context.SaveChanges();

            return RedirectToAction(nameof(Platforms));
        }

        // ======================AddPlatform POST ======================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddPlatform(int platformId, string url)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(url))
            {
                return RedirectToAction(nameof(Platforms));
            }

            UserPlatform? userPlatform = _context.UserPlatforms
                .SingleOrDefault(up =>
                    up.UserId == userId &&
                    up.PlatformId == platformId);

            if (userPlatform == null)
            {
                userPlatform = new UserPlatform
                {
                    UserId = userId.Value,
                    PlatformId = platformId,
                    Url = url
                };

                _context.UserPlatforms.Add(userPlatform);
            }
            else
            {
                userPlatform.Url = url;
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Platforms));
        }
        //--------------------User Update---------------
        [HttpGet]
        public IActionResult Edit()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            User? user = _context.Users
                .SingleOrDefault(u => u.Id == userId);

            if (user == null)
                return RedirectToAction("Login", "Account");

            EditProfileViewModel model = new EditProfileViewModel
            {
                UserName = user.UserName!,
                Bio = user.Bio,
                CurrentProfileImage = user.ProfileImagePath
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EditProfileViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            User? user = _context.Users
                .SingleOrDefault(u => u.Id == userId);

            if (user == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.CurrentProfileImage = user.ProfileImagePath;
                return View(model);
            }

            // Check UserName uniqueness
            bool exists = _context.Users.Any(u =>
                u.UserName == model.UserName &&
                u.Id != user.Id);

            if (exists)
            {
                ModelState.AddModelError("UserName", "User Name already exists.");
                model.CurrentProfileImage = user.ProfileImagePath;
                return View(model);
            }

            user.UserName = model.UserName;
            user.Bio = model.Bio;

            // Upload Image
            if (model.ProfileImage != null && model.ProfileImage.Length > 0)
            {
                string extension = Path.GetExtension(model.ProfileImage.FileName);

                string fileName = Guid.NewGuid() + extension;

                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "profiles");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fullPath = Path.Combine(folder, fileName);

                using (FileStream stream = new FileStream(fullPath, FileMode.Create))
                {
                    model.ProfileImage.CopyTo(stream);
                }

                // Delete old image (except default image)
                if (!string.IsNullOrWhiteSpace(user.ProfileImagePath) &&
                    !user.ProfileImagePath.EndsWith("default-profile.png"))
                {
                    string oldImage = Path.Combine(
                        _environment.WebRootPath,
                        user.ProfileImagePath.TrimStart('/'));

                    if (System.IO.File.Exists(oldImage))
                    {
                        System.IO.File.Delete(oldImage);
                    }
                }

                user.ProfileImagePath = "/profiles/" + fileName;
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


        //-----------Change Password Get -------------------
        [HttpGet]
        public IActionResult ChangePassword()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            return View();
        }
        //-----------Change Password Post -------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            User? user = _context.Users
                .SingleOrDefault(u => u.Id == userId);

            if (user == null)
                return RedirectToAction("Login", "Account");

            if (user.Password != model.CurrentPassword)
            {
                ModelState.AddModelError(
                    "CurrentPassword",
                    "Current Password is incorrect.");

                return View(model);
            }

            user.Password = model.NewPassword;

            _context.SaveChanges();

            TempData["Success"] = "Password changed successfully.";

            return RedirectToAction(nameof(ChangePassword));
        }


        //==================================================
        // Manage Platforms
        //==================================================

        [HttpGet]
        public IActionResult Platforms()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            List<PlatformRowViewModel> model = _context.Platforms

                .GroupJoin(
                    _context.UserPlatforms.Where(x => x.UserId == userId),
                    p => p.Id,
                    up => up.PlatformId,
                    (platform, userPlatform) => new { platform, userPlatform }
                )

                .SelectMany(
                    x => x.userPlatform.DefaultIfEmpty(),
                    (x, up) => new PlatformRowViewModel
                    {
                        PlatformId = x.platform.Id,
                        PlatformName = x.platform.Name,
                        IconPath = x.platform.IconPath,

                        UserPlatformId = up != null ? up.Id : null,

                        Url = up != null ? up.Url : ""
                    })

                .OrderBy(x => x.PlatformName)

                .ToList();

            return View("AddPlatform", new ManagePlatformsViewModel
            {
                Platforms = model
            });
        }

        //---------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SavePlatform(PlatformRowViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            UserPlatform? userPlatform = _context.UserPlatforms

                .SingleOrDefault(x =>
                    x.UserId == userId &&
                    x.PlatformId == model.PlatformId);

            if (userPlatform == null)
            {
                userPlatform = new UserPlatform
                {
                    UserId = userId.Value,
                    PlatformId = model.PlatformId,
                    Url = model.Url
                };

                _context.UserPlatforms.Add(userPlatform);
            }
            else
            {
                userPlatform.Url = model.Url;
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Platforms));
        }

        //==================================================
        // Delete Account
        //==================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAccount()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            User? user = _context.Users
                .Include(u => u.UserPlatforms)
                .Include(u => u.Posts)
                .SingleOrDefault(u => u.Id == userId);

            if (user == null)
                return RedirectToAction("Login", "Account");
            // Delete Profile Image (except default)

            if (!string.IsNullOrWhiteSpace(user.ProfileImagePath))
            {
                string imageName = Path.GetFileName(user.ProfileImagePath);

                if (!imageName.Equals("default-profile.png", StringComparison.OrdinalIgnoreCase) )
                    
                {
                    string imagePath = Path.Combine(
                        _environment.WebRootPath,
                        user.ProfileImagePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));

                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }
            }

            _context.UserPlatforms.RemoveRange(user.UserPlatforms);

            _context.Posts.RemoveRange(user.Posts);

            _context.Users.Remove(user);

            _context.SaveChanges();

            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }













    }
}