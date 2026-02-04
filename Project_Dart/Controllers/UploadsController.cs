using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_Dart.Data;
using Project_Dart.Models;
using System.Security.Claims;

namespace Project_Dart.Controllers
{
    public class UploadsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public UploadsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ============================
        // USER: Upload Video Page
        // ============================
        [Authorize]
        public IActionResult Create()
        {
            ViewData["CategoryId"] =
                new SelectList(_context.Category, "Id", "CategoryName");
            return View();
        }

        // USER: Save Video
       
    
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(Uploads upload)
        {
            
            upload.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            
            ModelState.Remove("UserId");

            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] =
                    new SelectList(_context.Category, "Id", "CategoryName", upload.CategoryId);
                return View(upload);
            }

            // Video Save
            string videoFolder = Path.Combine(_env.WebRootPath, "videos");
            Directory.CreateDirectory(videoFolder);

            string videoFileName = Guid.NewGuid() + Path.GetExtension(upload.VideoFile.FileName);
            string videoPath = Path.Combine(videoFolder, videoFileName);

            using (var stream = new FileStream(videoPath, FileMode.Create))
            {
                await upload.VideoFile.CopyToAsync(stream);
            }

            upload.VideoPath = "/videos/" + videoFileName;

            // Thumbnail Save 
            if (upload.ThumbnailFile != null)
            {
                string thumbFolder = Path.Combine(_env.WebRootPath, "thumbnails");
                Directory.CreateDirectory(thumbFolder);

                string thumbName = Guid.NewGuid() + Path.GetExtension(upload.ThumbnailFile.FileName);
                string thumbPath = Path.Combine(thumbFolder, thumbName);

                using (var stream = new FileStream(thumbPath, FileMode.Create))
                {
                    await upload.ThumbnailFile.CopyToAsync(stream);
                }

                upload.ThumbnailUrl = "/thumbnails/" + thumbName;
            }

            upload.Status = VideoStatus.Pending;
            upload.UploadDate = DateTime.Now;
            upload.Views = 0;

            _context.Add(upload);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyVideos));
        }

      
        
    
        [Authorize]
        public async Task<IActionResult> MyVideos()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var videos = await _context.Uploads
                .Include(v => v.Category)
                .Where(v =>
                    v.Status == VideoStatus.Approved &&
                    v.UserId == userId
                )
                .OrderByDescending(v => v.UploadDate)
                .ToListAsync();

            return View(videos);
        }


       
        // Pending Videos
        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Pending()
        {
            var videos = await _context.Uploads
                .Include(v => v.Category)
                .Where(v => v.Status == VideoStatus.Pending)
                .OrderByDescending(v => v.UploadDate)
                .ToListAsync();

            return View(videos);
        }

       
        // ADMIN: Approve Video
        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var video = await _context.Uploads.FindAsync(id);
            if (video == null) return NotFound();

            video.Status = VideoStatus.Approved;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Pending));
        }

        
        // ADMIN: Reject Video
        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            var video = await _context.Uploads.FindAsync(id);
            if (video == null) return NotFound();

            video.Status = VideoStatus.Rejected;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Pending));
        }
    }
}
