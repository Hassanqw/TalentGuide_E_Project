using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_Dart.Areas.Identity.Data;
using Project_Dart.Data;
using Project_Dart.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Project_Dart.Controllers
{
    public class VideosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VideosController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            // Fetch categories
            var categories = await _context.Category.ToListAsync();

            // Fetch videos with Category included
            var videosQuery = _context.Uploads
                .Include(v => v.Category)
                .Where(v => v.Privacy == OptionsPrivacy.Public && v.Status == VideoStatus.Approved)
                .AsQueryable();

            // Filter by category if provided
            if (categoryId.HasValue)
            {
                videosQuery = videosQuery.Where(v => v.CategoryId == categoryId.Value);
            }

            var videos = await videosQuery.ToListAsync();

            // Strongly typed ViewModel
            var viewModel = new VideosIndexViewModel
            {
                Videos = videos,
                Categories = categories,
                SelectedCategoryId = categoryId
            };

            return View(viewModel);
        }
        // ===============================
        // WATCH VIDEO
        // /Video/Watch/5
        // ===============================
        // ============================
        public async Task<IActionResult> Watch(int id)
        {
            var video = await _context.Uploads
                .Include(v => v.Category)
                .FirstOrDefaultAsync(v => v.Id == id && v.Status == VideoStatus.Approved);

            if (video == null) return NotFound();

            video.Views += 1;
            await _context.SaveChangesAsync();

            var likes = await _context.VideoReactions
                .CountAsync(r => r.UploadId == id && r.Reaction == ReactionType.Like);

            var dislikes = await _context.VideoReactions
                .CountAsync(r => r.UploadId == id && r.Reaction == ReactionType.Dislike);

            var comments = await _context.Comments
                .Include(c => c.User)
                .Where(c => c.UploadId == id)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var suggestedVideos = await _context.Uploads
     .Where(v => v.Id != id)
     .OrderByDescending(v => v.UploadDate)
     .Take(6)
     .ToListAsync();

            ViewBag.SuggestedVideos = suggestedVideos;


            ViewBag.Likes = likes;
            ViewBag.Dislikes = dislikes;
            ViewBag.Comments = comments;

            return View(video);
        }

        // ============================
        // LIKE / DISLIKE
        // ============================
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> React(int uploadId, ReactionType reaction)
        {
            var userId = _userManager.GetUserId(User)!;

            var existing = await _context.VideoReactions
                .FirstOrDefaultAsync(r => r.UploadId == uploadId && r.UserId == userId);

            if (existing == null)
            {
                _context.VideoReactions.Add(new VideoReaction
                {
                    UploadId = uploadId,
                    UserId = userId,
                    Reaction = reaction
                });
            }
            else
            {
                if (existing.Reaction == reaction)
                    _context.VideoReactions.Remove(existing);
                else
                    existing.Reaction = reaction;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Watch", new { id = uploadId });
        }

        // ============================
        // ADD COMMENT
        // ============================
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddComment(int uploadId, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return RedirectToAction("Watch", new { id = uploadId });

            var userId = _userManager.GetUserId(User)!;

            _context.Comments.Add(new Comment
            {
                UploadId = uploadId,
                UserId = userId,
                Text = text
            });

            await _context.SaveChangesAsync();
            return RedirectToAction("Watch", new { id = uploadId });
        }

    }


    public class VideosIndexViewModel
    {
        public List<Uploads> Videos { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
    }
}






