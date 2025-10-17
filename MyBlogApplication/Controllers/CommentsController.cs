using Microsoft.AspNetCore.Mvc;
using MyBlogApplication.Data;
using MyBlogApplication.Models;

namespace MyBlogApplication.Controllers
{
    public class CommentsController : Controller
    {
        private readonly BlogDBContext _context;
        public CommentsController(BlogDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int PostId, string User, string UserComments)
        {
            if (string.IsNullOrWhiteSpace(User) || string.IsNullOrWhiteSpace(UserComments))
            {
                TempData["Error"] = "Name and Comments cannot be empty.";
                return RedirectToAction("Details", "BlogPost", new { Id = PostId });
                
            }

            var comment = new Comments
            {
                PostId = PostId,
                Author = User,
                Content = UserComments,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Comments added successfully.";

            return RedirectToAction("Details", "BlogPost", new { Id = PostId });
        }
    }
}
