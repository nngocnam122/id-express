using System.Diagnostics;
using IDExpress_25May2025.Models;
using Microsoft.AspNetCore.Mvc;

namespace IDExpress_25May2025.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
		public IActionResult Index()
        {
			ViewBag.Title = "ID Express - Vận Chuyển Quốc Tế Uy Tín Hàng Đầu";
			return View();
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
    }
}
