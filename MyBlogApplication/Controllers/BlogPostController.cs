using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyBlogApplication.Data;
using MyBlogApplication.Models;

namespace MyBlogApplication.Controllers
{
    public class BlogPostController : Controller
    {
        private readonly BlogDBContext _context;
        public BlogPostController(BlogDBContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }


            var blogPost = await _context.BlogPosts.Include(p => p.User)
                .ToListAsync();
            return View(blogPost);
        }
        public IActionResult Create()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BlogPost BlogDetails)
        {

            if(string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }



            //BlogDetails.UserId = 1; // Hardcoded for simplicity

            //login için kullanıcı detaylarını getir

            string userEmail = HttpContext.Session.GetString("UserEmail");
            
            var UserDetails = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == userEmail);

            BlogDetails.UserId = UserDetails.Id;


            ModelState.Remove("User");
            ModelState.Remove("Comments");

            if (ModelState.IsValid)
            {
                _context.Add(BlogDetails);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(BlogDetails);
        }

        public async Task<IActionResult> Details(int Id, string returnUrl=null)
        {
            var blogDetails = await _context.BlogPosts
                .Include(p => p.User)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.Id == Id);
            if(blogDetails == null)
            {
                return NotFound();
            }

            ViewBag.returnUrl = returnUrl ?? Url.Action("Index", "Home");

            return View(blogDetails);
        }

        public async Task<IActionResult> Edit(int Id)
        {
            var blogDetails = await _context.BlogPosts.FindAsync(Id);
            if (blogDetails == null)
            {
                return NotFound();
            }
            return View(blogDetails);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int Id, BlogPost blogDetails)
        {
            blogDetails.UserId = 1;
            ModelState.Remove("User"); // Exclude User from validation
            ModelState.Remove("Comments"); // Exclude Comments from validation

            if (Id != blogDetails.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                _context.Update(blogDetails);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(blogDetails);

        }

        public async Task<IActionResult> Delete(int Id)
        {
            var blogDetails = await _context.BlogPosts
                .Include(p => p.User).FirstOrDefaultAsync(p => p.Id == Id);
            if(blogDetails == null)
            {
                return NotFound();
            }
            return View(blogDetails);
        }
        [HttpPost,ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int Id)
        {
            var blogDetails = await _context.BlogPosts.FindAsync(Id);
            if (blogDetails == null)
            {
                return NotFound();
            }
            _context.BlogPosts.Remove(blogDetails);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

