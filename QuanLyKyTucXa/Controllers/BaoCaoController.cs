using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Services;
using QuanLyKyTucXa.ViewModels;

namespace QuanLyKyTucXa.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BaoCaoController : Controller
    {
        private readonly IBaoCaoService _baoCaoService;

        public BaoCaoController(IBaoCaoService baoCaoService)
        {
            _baoCaoService = baoCaoService;
        }

        public IActionResult Index()
        {
            var model = new BaoCaoVM
            {
                Nam = DateTime.Now.Year,
                Thang = DateTime.Now.Month
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> XuatSinhVien()
        {
            var data = await _baoCaoService.XuatBaoCaoSinhVienAsync();
            return File(data,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_SinhVien_{DateTime.Now:ddMMyyyy}.xlsx");
        }

        [HttpPost]
        public async Task<IActionResult> XuatPhong()
        {
            var data = await _baoCaoService.XuatBaoCaoPhongAsync();
            return File(data,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_Phong_{DateTime.Now:ddMMyyyy}.xlsx");
        }

        [HttpPost]
        public async Task<IActionResult> XuatDangKy(BaoCaoVM model)
        {
            var data = await _baoCaoService.XuatBaoCaoDangKyAsync(model);
            return File(data,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_DangKy_{DateTime.Now:ddMMyyyy}.xlsx");
        }

        [HttpPost]
        public async Task<IActionResult> XuatTongHop(BaoCaoVM model)
        {
            var data = await _baoCaoService.XuatBaoCaoTongHopAsync(model);
            return File(data,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_TongHop_{DateTime.Now:ddMMyyyy}.xlsx");
        }
    }
}