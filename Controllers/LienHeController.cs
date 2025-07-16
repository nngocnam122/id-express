using Microsoft.AspNetCore.Mvc;

namespace IDExpress_25May2025.Controllers
{
	public class LienHeController : Controller
	{
		[Route("lien-he")]
		public IActionResult Index()
		{
			ViewBag.Title = "Liên hệ với chúng tôi | ID Express";
			return View();
		}
	}
}
