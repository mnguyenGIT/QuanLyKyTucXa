using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;
using QuanLyKyTucXa.Services;
using QuanLyKyTucXa.ViewModels;

namespace QuanLyKyTucXa.Controllers
{
    [Authorize]
    public class DangKyPhongController : Controller
    {
        private readonly IDangKyPhongService _dangKyService;
        private readonly ISinhVienService _sinhVienService;
        private readonly IPhongService _phongService;
        private readonly AppDbContext _context;
        private readonly UserManager<NguoiDung> _userManager;

        public DangKyPhongController(IDangKyPhongService dangKyService,
            ISinhVienService sinhVienService,
            IPhongService phongService,
            AppDbContext context,
            UserManager<NguoiDung> userManager)
        {
            _dangKyService = dangKyService;
            _sinhVienService = sinhVienService;
            _phongService = phongService;
            _context = context;
            _userManager = userManager;
        }

        // GET: /DangKyPhong - Admin quan ly tat ca
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(TrangThaiDangKy? trangThai)
        {
            ViewData["TrangThai"] = trangThai;
            var danhSach = await _dangKyService.LayTatCaAsync(trangThai);
            return View(danhSach);
        }

        // GET: /DangKyPhong/ChiTiet/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var dangKy = await _dangKyService.LayTheoIdAsync(id);
            if (dangKy == null) return NotFound();
            return View(dangKy);
        }

        // GET: /DangKyPhong/TaoDangKy - Admin them moi
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TaoDangKy()
        {
            await NapDropdownAsync();
            return View(new DangKyPhongVM());
        }

        // POST: /DangKyPhong/TaoDangKy
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoDangKy(DangKyPhongVM model)
        {
            if (!ModelState.IsValid)
            {
                await NapDropdownAsync();
                return View(model);
            }

            if (await _dangKyService.KiemTraDaDangKyAsync(model.SinhVienId))
            {
                ModelState.AddModelError(string.Empty, "Sinh vien nay da co dang ky dang cho duyet hoac da duoc duyet");
                await NapDropdownAsync();
                return View(model);
            }

            var dangKy = new DangKyPhong
            {
                SinhVienId = model.SinhVienId,
                PhongId = model.PhongId,
                GhiChu = model.GhiChu
            };

            var ketQua = await _dangKyService.TaoDangKyAsync(dangKy);
            if (ketQua)
            {
                TempData["ThanhCong"] = "Tao dang ky phong thanh cong!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Co loi xay ra, vui long thu lai");
            await NapDropdownAsync();
            return View(model);
        }

        // POST: /DangKyPhong/Duyet/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duyet(int id)
        {
            var ketQua = await _dangKyService.DuyetAsync(id);
            TempData[ketQua ? "ThanhCong" : "Loi"] = ketQua ? "Duyet dang ky thanh cong!" : "Co loi xay ra";
            return RedirectToAction(nameof(Index));
        }

        // POST: /DangKyPhong/TuChoi/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TuChoi(int id, string lyDo)
        {
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                TempData["Loi"] = "Vui long nhap ly do tu choi";
                return RedirectToAction(nameof(Index));
            }

            var ketQua = await _dangKyService.TuChoiAsync(id, lyDo);
            TempData[ketQua ? "ThanhCong" : "Loi"] = ketQua ? "Da tu choi dang ky!" : "Co loi xay ra";
            return RedirectToAction(nameof(Index));
        }

        // POST: /DangKyPhong/Huy/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Huy(int id)
        {
            var ketQua = await _dangKyService.HuyAsync(id);
            TempData[ketQua ? "ThanhCong" : "Loi"] = ketQua ? "Da huy dang ky!" : "Co loi xay ra";
            return RedirectToAction(nameof(Index));
        }

        // GET: /DangKyPhong/DangKyCuaToi - SinhVien xem dang ky cua minh
        [Authorize(Roles = "SinhVien")]
        public async Task<IActionResult> DangKyCuaToi()
        {
            var nguoiDung = await _userManager.GetUserAsync(User);
            var sinhVien = await _context.SinhViens
                .FirstOrDefaultAsync(sv => sv.NguoiDungId == nguoiDung!.Id);

            if (sinhVien == null)
            {
                TempData["Loi"] = "Khong tim thay thong tin sinh vien cua ban";
                return RedirectToAction("Index", "TrangChu");
            }

            var danhSach = await _dangKyService.LayTheySinhVienAsync(sinhVien.Id);
            return View(danhSach);
        }

        // GET: /DangKyPhong/TaoDangKySV - SinhVien tu dang ky
        [Authorize(Roles = "SinhVien")]
        public async Task<IActionResult> TaoDangKySV()
        {
            var nguoiDung = await _userManager.GetUserAsync(User);
            var sinhVien = await _context.SinhViens
                .FirstOrDefaultAsync(sv => sv.NguoiDungId == nguoiDung!.Id);

            if (sinhVien == null) return RedirectToAction("DangKyCuaToi");

            if (await _dangKyService.KiemTraDaDangKyAsync(sinhVien.Id))
            {
                TempData["Loi"] = "Ban da co dang ky dang cho duyet hoac da duoc duyet";
                return RedirectToAction("DangKyCuaToi");
            }

            var dsPhong = await _phongService.LayPhongConTrongAsync();
            ViewBag.DsPhong = new SelectList(dsPhong, "Id", "MaPhong");
            ViewBag.SinhVienId = sinhVien.Id;
            return View();
        }

        // POST: /DangKyPhong/TaoDangKySV
        [HttpPost]
        [Authorize(Roles = "SinhVien")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoDangKySV(int PhongId, int SinhVienId, string? GhiChu)
        {
            var dangKy = new DangKyPhong
            {
                SinhVienId = SinhVienId,
                PhongId = PhongId,
                GhiChu = GhiChu
            };

            var ketQua = await _dangKyService.TaoDangKyAsync(dangKy);
            TempData[ketQua ? "ThanhCong" : "Loi"] = ketQua
                ? "Dang ky phong thanh cong! Vui long cho admin duyet."
                : "Co loi xay ra, vui long thu lai";

            return RedirectToAction("DangKyCuaToi");
        }

        private async Task NapDropdownAsync()
        {
            var dsSinhVien = await _sinhVienService.LayTatCaAsync();
            var dsPhong = await _phongService.LayPhongConTrongAsync();
            ViewBag.DsSinhVien = new SelectList(dsSinhVien, "Id", "HoTen");
            ViewBag.DsPhong = new SelectList(dsPhong, "Id", "MaPhong");
        }
    }
}