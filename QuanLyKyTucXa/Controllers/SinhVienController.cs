using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Models;
using QuanLyKyTucXa.Services;
using QuanLyKyTucXa.ViewModels;

namespace QuanLyKyTucXa.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SinhVienController : Controller
    {
        private readonly ISinhVienService _sinhVienService;

        public SinhVienController(ISinhVienService sinhVienService)
        {
            _sinhVienService = sinhVienService;
        }

        // GET: /SinhVien
        public async Task<IActionResult> Index(string? tuKhoa)
        {
            ViewData["TuKhoa"] = tuKhoa;
            var danhSach = await _sinhVienService.LayTatCaAsync(tuKhoa);
            return View(danhSach);
        }

        // GET: /SinhVien/ChiTiet/5
        public async Task<IActionResult> ChiTiet(int id)
        {
            var sinhVien = await _sinhVienService.LayTheoIdAsync(id);
            if (sinhVien == null) return NotFound();
            return View(sinhVien);
        }

        // GET: /SinhVien/ThemMoi
        public IActionResult ThemMoi() => View();

        // POST: /SinhVien/ThemMoi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemMoi(SinhVienVM model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _sinhVienService.KiemTraMaSVTonTaiAsync(model.MaSV))
            {
                ModelState.AddModelError("MaSV", "Ma sinh vien nay da ton tai");
                return View(model);
            }

            var sinhVien = new SinhVien
            {
                MaSV = model.MaSV,
                HoTen = model.HoTen,
                Lop = model.Lop,
                Khoa = model.Khoa,
                SoDienThoai = model.SoDienThoai,
                DiaChi = model.DiaChi,
                NgayTao = DateTime.Now
            };

            var ketQua = await _sinhVienService.ThemMoiAsync(sinhVien);
            if (ketQua)
            {
                TempData["ThanhCong"] = "Them sinh vien thanh cong!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Co loi xay ra, vui long thu lai");
            return View(model);
        }

        // GET: /SinhVien/ChinhSua/5
        public async Task<IActionResult> ChinhSua(int id)
        {
            var sinhVien = await _sinhVienService.LayTheoIdAsync(id);
            if (sinhVien == null) return NotFound();

            var model = new SinhVienVM
            {
                Id = sinhVien.Id,
                MaSV = sinhVien.MaSV,
                HoTen = sinhVien.HoTen,
                Lop = sinhVien.Lop,
                Khoa = sinhVien.Khoa,
                SoDienThoai = sinhVien.SoDienThoai,
                DiaChi = sinhVien.DiaChi
            };
            return View(model);
        }

        // POST: /SinhVien/ChinhSua/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(int id, SinhVienVM model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _sinhVienService.KiemTraMaSVTonTaiAsync(model.MaSV, id))
            {
                ModelState.AddModelError("MaSV", "Ma sinh vien nay da ton tai");
                return View(model);
            }

            var sinhVien = await _sinhVienService.LayTheoIdAsync(id);
            if (sinhVien == null) return NotFound();

            sinhVien.MaSV = model.MaSV;
            sinhVien.HoTen = model.HoTen;
            sinhVien.Lop = model.Lop;
            sinhVien.Khoa = model.Khoa;
            sinhVien.SoDienThoai = model.SoDienThoai;
            sinhVien.DiaChi = model.DiaChi;

            var ketQua = await _sinhVienService.CapNhatAsync(sinhVien);
            if (ketQua)
            {
                TempData["ThanhCong"] = "Cap nhat sinh vien thanh cong!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Co loi xay ra, vui long thu lai");
            return View(model);
        }

        // GET: /SinhVien/Xoa/5
        public async Task<IActionResult> Xoa(int id)
        {
            var sinhVien = await _sinhVienService.LayTheoIdAsync(id);
            if (sinhVien == null) return NotFound();
            return View(sinhVien);
        }

        // POST: /SinhVien/Xoa/5
        [HttpPost, ActionName("Xoa")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaXacNhan(int id)
        {
            var ketQua = await _sinhVienService.XoaAsync(id);
            if (ketQua)
                TempData["ThanhCong"] = "Xoa sinh vien thanh cong!";
            else
                TempData["Loi"] = "Co loi xay ra khi xoa";

            return RedirectToAction(nameof(Index));
        }
    }
}