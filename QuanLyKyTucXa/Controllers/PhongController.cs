using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Models;
using QuanLyKyTucXa.Services;
using QuanLyKyTucXa.ViewModels;

namespace QuanLyKyTucXa.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PhongController : Controller
    {
        private readonly IPhongService _phongService;

        public PhongController(IPhongService phongService)
        {
            _phongService = phongService;
        }

        public async Task<IActionResult> Index(string? tuKhoa, TrangThaiPhong? trangThai)
        {
            ViewData["TuKhoa"] = tuKhoa;
            ViewData["TrangThai"] = trangThai;
            var danhSach = await _phongService.LayTatCaAsync(tuKhoa, trangThai);
            return View(danhSach);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var phong = await _phongService.LayTheoIdAsync(id);
            if (phong == null) return NotFound();
            return View(phong);
        }

        public IActionResult ThemMoi() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemMoi(PhongVM model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _phongService.KiemTraMaPhongTonTaiAsync(model.MaPhong))
            {
                ModelState.AddModelError("MaPhong", "Ma phong nay da ton tai");
                return View(model);
            }

            var phong = new Phong
            {
                MaPhong = model.MaPhong,
                Tang = model.Tang,
                SucChua = model.SucChua,
                SoNguoiHienTai = model.SoNguoiHienTai,
                MoTa = model.MoTa,
                TrangThai = model.TrangThai,
                NgayTao = DateTime.Now
            };

            var ketQua = await _phongService.ThemMoiAsync(phong);
            if (ketQua)
            {
                TempData["ThanhCong"] = "Them phong thanh cong!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Co loi xay ra, vui long thu lai");
            return View(model);
        }

        public async Task<IActionResult> ChinhSua(int id)
        {
            var phong = await _phongService.LayTheoIdAsync(id);
            if (phong == null) return NotFound();

            var model = new PhongVM
            {
                Id = phong.Id,
                MaPhong = phong.MaPhong,
                Tang = phong.Tang,
                SucChua = phong.SucChua,
                SoNguoiHienTai = phong.SoNguoiHienTai,
                MoTa = phong.MoTa,
                TrangThai = phong.TrangThai
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(int id, PhongVM model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _phongService.KiemTraMaPhongTonTaiAsync(model.MaPhong, id))
            {
                ModelState.AddModelError("MaPhong", "Ma phong nay da ton tai");
                return View(model);
            }

            var phong = await _phongService.LayTheoIdAsync(id);
            if (phong == null) return NotFound();

            phong.MaPhong = model.MaPhong;
            phong.Tang = model.Tang;
            phong.SucChua = model.SucChua;
            phong.SoNguoiHienTai = model.SoNguoiHienTai;
            phong.MoTa = model.MoTa;
            phong.TrangThai = model.TrangThai;

            var ketQua = await _phongService.CapNhatAsync(phong);
            if (ketQua)
            {
                TempData["ThanhCong"] = "Cap nhat phong thanh cong!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Co loi xay ra, vui long thu lai");
            return View(model);
        }

        public async Task<IActionResult> Xoa(int id)
        {
            var phong = await _phongService.LayTheoIdAsync(id);
            if (phong == null) return NotFound();
            return View(phong);
        }

        [HttpPost, ActionName("Xoa")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaXacNhan(int id)
        {
            var ketQua = await _phongService.XoaAsync(id);
            TempData[ketQua ? "ThanhCong" : "Loi"] = ketQua ? "Xoa phong thanh cong!" : "Co loi xay ra khi xoa";
            return RedirectToAction(nameof(Index));
        }
    }
}