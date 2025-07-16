using Microsoft.AspNetCore.Mvc;

namespace IDExpress_25May2025.Controllers
{
	public class TaiKhoanController : Controller
	{
		[Route("tai-khoan")]
		public IActionResult Index()
		{
			ViewBag.Title = "Tài khoản | ID Express";
			return View();
		}
	}
}
