using Microsoft.AspNetCore.Mvc;
using SocialLinks.Data;
using SocialLinks.Models;
using SocialLinks.ViewModels;

namespace SocialLinks.Controllers
{
    public class AccountController : Controller
    {
        private readonly SocialLinksContext _context;

        public AccountController(SocialLinksContext context)
        {
            _context = context;
        }

        // ================= Register =================

        [HttpGet]
        public IActionResult Register()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_context.Users.Any(u => u.UserName == model.UserName))
            {
                ModelState.AddModelError(nameof(model.UserName),
                    "This username is already taken.");

                return View(model);
            }

            if (_context.Users.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError(nameof(model.Email),
                    "This email is already registered.");

                return View(model);
            }

            User user = new User
            {
                UserName = model.UserName,
                Email = model.Email,
                Password = model.Password
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.UserName!);

            return RedirectToAction("Index", "Home");
        }

        // ================= Login =================

        [HttpGet]

        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            User? user = _context.Users.SingleOrDefault(u =>
                u.Email == model.Email &&
                u.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid Email or Password.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.UserName!);

            return RedirectToAction("Index", "Home");
        }

        // ================= Logout =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}