using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MyBlogApplication.Data;
using MyBlogApplication.Models;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace MyBlogApplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly BlogDBContext _context;
        public AccountController(BlogDBContext context)
        {
            _context = context;

        }
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if(await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email is already in registered.");
                return View(model);
            }

            string passwordHash = HashPassword(model.Password);

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHash = passwordHash,
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            // store session for login

            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.Name);

            return RedirectToAction("Index", "Home");
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public  IActionResult login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if(user == null || !VerifyPassword(model.Password,user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Email ya da parola hatalı.");
                return View(model);
            }




            // store session for login

            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.Name);

            return RedirectToAction("Index", "Home");

            
        }

        private bool VerifyPassword(string EnteredPassword, string storedHashPassword)
        {
            return HashPassword(EnteredPassword) == storedHashPassword;
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
