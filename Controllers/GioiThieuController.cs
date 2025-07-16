using Microsoft.AspNetCore.Mvc;

namespace IDExpress_25May2025.Controllers
{
	public class GioiThieuController : Controller
	{
		[Route("gioi-thieu")]
		public IActionResult Index()
		{
			ViewBag.Title = "Về ID EXPRESS";
			return View();
		}
	}
}
