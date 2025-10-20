using BirFikrimVar.Data;
using BirFikrimVar.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BirFikrimVar.Controllers
{
    public class PostController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PostController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var user = AccountController.CurrentUser;

            var posts = _context.Posts
                .Include(p => p.User)
                .Include(p => p.Likes)
                .AsQueryable();

            posts = posts.Where(p => p.IsPublic || (user != null && p.UserId == user.Id));

            if (!string.IsNullOrEmpty(search))
            {
                posts = posts.Where(p => p.Title.Contains(search) || p.Content.Contains(search));
            }

            return View(await posts.ToListAsync());
        }

        public async Task<IActionResult> MyPosts()
        {
            if (AccountController.CurrentUser == null)
                return RedirectToAction("Login", "Account");

            var userId = AccountController.CurrentUser.Id;

            var posts = await _context.Posts
                .Include(p => p.Likes)
                .Where(p => p.UserId == userId)
                .ToListAsync();

            return View(posts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var post = await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Likes)
                .Include(p => p.Comments)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();

            if (!post.IsPublic && (AccountController.CurrentUser == null || post.UserId != AccountController.CurrentUser.Id))
            {
                return Forbid();
            }

            return View(post);
        }

        public IActionResult Create()
        {
            if (AccountController.CurrentUser == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Post post)
        {
            if (AccountController.CurrentUser == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(post);

            post.UserId = AccountController.CurrentUser.Id;
            post.DateCreated = DateTime.Now;

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Post created successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null) return NotFound();

            if (post.UserId != AccountController.CurrentUser?.Id)
                return Forbid();

            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Post post)
        {
            if (post.UserId != AccountController.CurrentUser?.Id)
                return Forbid();

            if (!ModelState.IsValid)
                return View(post);

            _context.Posts.Update(post);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Post updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null) return NotFound();

            if (post.UserId != AccountController.CurrentUser?.Id)
                return Forbid();

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Post deleted!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Like(int postId)
        {
            if (AccountController.CurrentUser == null)
                return RedirectToAction("Login", "Account");

            var userId = AccountController.CurrentUser.Id;

            bool alreadyLiked = await _context.Likes.AnyAsync(l => l.PostId == postId && l.UserId == userId);

            if (!alreadyLiked)
            {
                _context.Likes.Add(new Like { PostId = postId, UserId = userId });
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", new { id = postId });
        }
    }
}
