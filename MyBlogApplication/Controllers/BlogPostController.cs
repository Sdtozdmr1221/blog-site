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
            var blogPost = await _context.BlogPosts.Include(p => p.User)
                .ToListAsync();
            return View(blogPost);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BlogPost BlogDetails)
        {

            BlogDetails.UserId = 1; // Hardcoded for simplicity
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

        public async Task<IActionResult> Details(int Id)
        {
            var blogDetails = await _context.BlogPosts
                .Include(p => p.User)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.Id == Id);
            if(blogDetails == null)
            {
                return NotFound();
            }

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

