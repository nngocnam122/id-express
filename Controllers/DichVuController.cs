using Microsoft.AspNetCore.Mvc;

namespace IDExpress_25May2025.Controllers
{
	public class DichVuController : Controller
	{
		[Route("dich-vu")]
		public IActionResult Index()
		{
			ViewBag.Title = "Dịch vụ | ID Express";
			return View();
		}

		[Route("dich-vu/duong-bay")]
		public IActionResult VanTaiDuongBay()
		{
			ViewBag.Title = "Vận Tải Đường Bay | ID Express";
			return View();
		}

		[Route("dich-vu/duong-bien")]
		public IActionResult VanTaiDuongBien()
		{
			ViewBag.Title = "Vận Tải Đường Biển | ID Express";
			return View();
		}

		[Route("dich-vu/kien-hang-nho")]
		public IActionResult KienHangNho()
		{
			ViewBag.Title = "Vận Tải Kiện Hàng Nhỏ (E-Packet) | ID Express";
			return View();
		}

		[Route("dich-vu/hang-kho")]
		public IActionResult HangKho()
		{
			ViewBag.Title = "Vận Tải Hàng Khó | ID Express";
			return View();
		}

		[Route("dich-vu/hang-cong-kenh")]
		public IActionResult HangCongKenh()
		{
			ViewBag.Title = "Vận Tải Hàng Cồng Kềnh, Tiểu Cảnh & Nệm Cao Su | ID Express";
			return View();
		}
	}
}
