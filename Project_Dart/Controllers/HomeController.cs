using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_Dart.Data;
using Project_Dart.Models;
using System.Diagnostics;

namespace Project_Dart.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;
        public HomeController(ILogger<HomeController> logger,AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }
      
        public async Task<IActionResult> Index(int? categoryId)
        {
            // Categories for top bar
            ViewBag.Categories = await _context.Category.ToListAsync();
            ViewBag.SelectedCategory = categoryId;

            // Base query: only APPROVED + PUBLIC videos
            var videosQuery = _context.Uploads
                .Include(v => v.Category)
                .Where(v =>
                    v.Status == VideoStatus.Approved &&
                    v.Privacy == OptionsPrivacy.Public
                );

            // Apply category filter if selected
            if (categoryId.HasValue)
            {
                videosQuery = videosQuery
                    .Where(v => v.CategoryId == categoryId.Value);
            }

            var videos = await videosQuery
                .OrderByDescending(v => v.UploadDate)
                .ToListAsync();

            return View(videos);
        }
    

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        public async Task<IActionResult> Search(string search, int? categoryId)
        {
            ViewBag.Categories = await _context.Category.ToListAsync();
            ViewBag.SelectedCategory = categoryId;
            ViewBag.Search = search;

            var videos = _context.Uploads
                .Include(v => v.Category)
                .AsQueryable();

            // ?? Search by Title OR Category
            if (!string.IsNullOrEmpty(search))
            {
                videos = videos.Where(v =>
                    v.Title.Contains(search) ||
                    v.Category.CategoryName.Contains(search)
                );
            }

            // ??? Category Filter
            if (categoryId != null)
            {
                videos = videos.Where(v => v.CategoryId == categoryId);
            }

            return View(await videos.ToListAsync());
        }


    }
}
