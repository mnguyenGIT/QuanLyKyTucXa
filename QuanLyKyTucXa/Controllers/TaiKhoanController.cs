using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;
using QuanLyKyTucXa.ViewModels;

namespace QuanLyKyTucXa.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly SignInManager<NguoiDung> _signInManager;
        private readonly UserManager<NguoiDung> _userManager;
        private readonly AppDbContext _context;

        public TaiKhoanController(SignInManager<NguoiDung> signInManager,
            UserManager<NguoiDung> userManager,
            AppDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
        }

        // GET: /TaiKhoan/DangNhap
        [HttpGet]
        public IActionResult DangNhap(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "TrangChu");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /TaiKhoan/DangNhap
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(DangNhapVM model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var ketQua = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.MatKhau,
                model.GhiNhoToi,
                lockoutOnFailure: false
            );

            if (ketQua.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "TrangChu");
            }

            ModelState.AddModelError(string.Empty, "Email hoac mat khau khong chinh xac");
            return View(model);
        }

        // POST: /TaiKhoan/DangXuat
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("DangNhap", "TaiKhoan");
        }

        // GET: /TaiKhoan/TuChoiTruyCap
        [HttpGet]
        public IActionResult TuChoiTruyCap()
        {
            return View();
        }

        // GET: /TaiKhoan/TaoTaiKhoan
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TaoTaiKhoan()
        {
            var dsSV = await _context.SinhViens
                .Where(sv => sv.NguoiDungId == null)
                .ToListAsync();
            ViewBag.DsSinhVien = new SelectList(dsSV, "Id", "HoTen");
            return View();
        }

        // POST: /TaiKhoan/TaoTaiKhoan
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoTaiKhoan(TaoTaiKhoanVM model)
        {
            if (!ModelState.IsValid)
            {
                var dsSV = await _context.SinhViens
                    .Where(sv => sv.NguoiDungId == null)
                    .ToListAsync();
                ViewBag.DsSinhVien = new SelectList(dsSV, "Id", "HoTen");
                return View(model);
            }

            var sinhVien = await _context.SinhViens.FindAsync(model.SinhVienId);
            if (sinhVien == null) return NotFound();

            var nguoiDung = new NguoiDung
            {
                UserName = model.Email,
                Email = model.Email,
                HoTen = sinhVien.HoTen,
                EmailConfirmed = true,
                IsActive = true
            };

            var ketQua = await _userManager.CreateAsync(nguoiDung, model.MatKhau);
            if (ketQua.Succeeded)
            {
                await _userManager.AddToRoleAsync(nguoiDung, "SinhVien");
                sinhVien.NguoiDungId = nguoiDung.Id;
                await _context.SaveChangesAsync();

                TempData["ThanhCong"] = $"Tao tai khoan thanh cong cho sinh vien {sinhVien.HoTen}!";
                return RedirectToAction("DanhSachTaiKhoan");
            }

            foreach (var err in ketQua.Errors)
                ModelState.AddModelError(string.Empty, err.Description);

            var dsSV2 = await _context.SinhViens
                .Where(sv => sv.NguoiDungId == null)
                .ToListAsync();
            ViewBag.DsSinhVien = new SelectList(dsSV2, "Id", "HoTen");
            return View(model);
        }

        // GET: /TaiKhoan/DanhSachTaiKhoan
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DanhSachTaiKhoan()
        {
            var danhSach = await _userManager.Users
                .Include(u => u.SinhVien)
                .ToListAsync();
            return View(danhSach);
        }

        // POST: /TaiKhoan/KhoaTaiKhoan
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KhoaTaiKhoan(string id)
        {
            var nguoiDung = await _userManager.FindByIdAsync(id);
            if (nguoiDung == null) return NotFound();

            nguoiDung.IsActive = !nguoiDung.IsActive;
            await _userManager.UpdateAsync(nguoiDung);

            TempData["ThanhCong"] = nguoiDung.IsActive ? "Da mo khoa tai khoan!" : "Da khoa tai khoan!";
            return RedirectToAction("DanhSachTaiKhoan");
        }
    }
}