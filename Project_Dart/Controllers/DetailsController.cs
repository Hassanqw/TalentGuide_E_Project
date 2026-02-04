using Microsoft.AspNetCore.Mvc;

namespace Project_Dart.Controllers
{
    public class DetailsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
