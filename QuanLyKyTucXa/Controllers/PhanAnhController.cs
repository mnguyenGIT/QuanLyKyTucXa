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
    public class PhanAnhController : Controller
    {
        private readonly IPhanAnhService _phanAnhService;
        private readonly ISinhVienService _sinhVienService;
        private readonly UserManager<NguoiDung> _userManager;
        private readonly AppDbContext _context;

        public PhanAnhController(IPhanAnhService phanAnhService,
            ISinhVienService sinhVienService,
            UserManager<NguoiDung> userManager,
            AppDbContext context)
        {
            _phanAnhService = phanAnhService;
            _sinhVienService = sinhVienService;
            _userManager = userManager;
            _context = context;
        }

        // GET: /PhanAnh - Chi Admin
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(TrangThaiPhanAnh? trangThai)
        {
            ViewData["TrangThai"] = trangThai;
            var danhSach = await _phanAnhService.LayTatCaAsync(trangThai);
            return View(danhSach);
        }

        // GET: /PhanAnh/ChiTiet/5 - Chi Admin
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var phanAnh = await _phanAnhService.LayTheoIdAsync(id);
            if (phanAnh == null) return NotFound();
            return View(phanAnh);
        }

        // GET: /PhanAnh/TaoPhanAnh - Admin them phan anh thay sinh vien
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TaoPhanAnh()
        {
            var dsSinhVien = await _sinhVienService.LayTatCaAsync();
            ViewBag.DsSinhVien = new SelectList(dsSinhVien, "Id", "HoTen");
            return View(new PhanAnhVM());
        }

        // POST: /PhanAnh/TaoPhanAnh - Admin
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoPhanAnh(PhanAnhVM model)
        {
            if (!ModelState.IsValid)
            {
                var dsSinhVien = await _sinhVienService.LayTatCaAsync();
                ViewBag.DsSinhVien = new SelectList(dsSinhVien, "Id", "HoTen");
                return View(model);
            }

            var phanAnh = new PhanAnh
            {
                TieuDe = model.TieuDe,
                NoiDung = model.NoiDung,
                SinhVienId = model.SinhVienId
            };

            var ketQua = await _phanAnhService.GuiPhanAnhAsync(phanAnh);
            if (ketQua)
            {
                TempData["ThanhCong"] = "Gui phan anh thanh cong!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Co loi xay ra");
            return View(model);
        }

        // POST: Cap nhat trang thai xu ly - Chi Admin
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatXuLy(int id, TrangThaiPhanAnh trangThai, string? phanHoi)
        {
            var ketQua = await _phanAnhService.CapNhatTrangThaiAsync(id, trangThai, phanHoi);
            TempData[ketQua ? "ThanhCong" : "Loi"] = ketQua
                ? "Cap nhat trang thai thanh cong!"
                : "Co loi xay ra";
            return RedirectToAction(nameof(Index));
        }

        // GET: /PhanAnh/PhanAnhCuaToi - Chi SinhVien
        [Authorize(Roles = "SinhVien")]
        public async Task<IActionResult> PhanAnhCuaToi()
        {
            var nguoiDung = await _userManager.GetUserAsync(User);
            var sinhVien = await _context.SinhViens
                .FirstOrDefaultAsync(sv => sv.NguoiDungId == nguoiDung!.Id);

            if (sinhVien == null)
                return RedirectToAction("Index", "TrangChu");

            var danhSach = await _phanAnhService.LayTheySinhVienAsync(sinhVien.Id);
            return View(danhSach);
        }

        // GET: /PhanAnh/GuiPhanAnh - Chi SinhVien
        [Authorize(Roles = "SinhVien")]
        public async Task<IActionResult> GuiPhanAnh()
        {
            return View();
        }

        // POST: /PhanAnh/GuiPhanAnh - Chi SinhVien
        [HttpPost]
        [Authorize(Roles = "SinhVien")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiPhanAnh(string TieuDe, string NoiDung)
        {
            if (string.IsNullOrWhiteSpace(TieuDe) || string.IsNullOrWhiteSpace(NoiDung))
            {
                TempData["Loi"] = "Vui long nhap day du tieu de va noi dung";
                return RedirectToAction("GuiPhanAnh");
            }

            // Lay SinhVienId tu user dang nhap, khong dung hidden field
            var nguoiDung = await _userManager.GetUserAsync(User);
            var sinhVien = await _context.SinhViens
                .FirstOrDefaultAsync(sv => sv.NguoiDungId == nguoiDung!.Id);

            if (sinhVien == null)
            {
                TempData["Loi"] = "Khong tim thay thong tin sinh vien. Vui long lien he admin.";
                return RedirectToAction("PhanAnhCuaToi");
            }

            var phanAnh = new PhanAnh
            {
                SinhVienId = sinhVien.Id,
                TieuDe = TieuDe,
                NoiDung = NoiDung
            };

            var ketQua = await _phanAnhService.GuiPhanAnhAsync(phanAnh);
            TempData[ketQua ? "ThanhCong" : "Loi"] = ketQua
                ? "Gui phan anh thanh cong!"
                : "Co loi xay ra, vui long thu lai";

            return RedirectToAction("PhanAnhCuaToi");
        }
    }
}