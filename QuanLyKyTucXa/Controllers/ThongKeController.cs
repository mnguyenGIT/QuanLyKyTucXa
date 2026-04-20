using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;
using QuanLyKyTucXa.ViewModels;

namespace QuanLyKyTucXa.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ThongKeController : Controller
    {
        private readonly AppDbContext _context;

        public ThongKeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tongSucChua = await _context.Phongs.SumAsync(p => p.SucChua);
            var tongNguoiO = await _context.Phongs.SumAsync(p => p.SoNguoiHienTai);

            var vm = new ThongKeVM
            {
                TongSinhVien = await _context.SinhViens.CountAsync(),
                TongPhong = await _context.Phongs.CountAsync(),
                PhongConTrong = await _context.Phongs.CountAsync(p => p.TrangThai == TrangThaiPhong.ConTrong),
                PhongDayPhong = await _context.Phongs.CountAsync(p => p.TrangThai == TrangThaiPhong.DayPhong),
                PhongDangSuaChua = await _context.Phongs.CountAsync(p => p.TrangThai == TrangThaiPhong.DangSuaChua),
                DangKyChoDuyet = await _context.DangKyPhongs.CountAsync(dk => dk.TrangThai == TrangThaiDangKy.ChoDuyet),
                DangKyDaDuyet = await _context.DangKyPhongs.CountAsync(dk => dk.TrangThai == TrangThaiDangKy.DaDuyet),
                PhanAnhChuaXuLy = await _context.PhanAnhs.CountAsync(pa => pa.TrangThai == TrangThaiPhanAnh.ChuaXuLy),
                PhanAnhDangXuLy = await _context.PhanAnhs.CountAsync(pa => pa.TrangThai == TrangThaiPhanAnh.DangXuLy),
                PhanAnhDaXuLy = await _context.PhanAnhs.CountAsync(pa => pa.TrangThai == TrangThaiPhanAnh.DaXuLy),
                TyLeLapDay = tongSucChua > 0 ? Math.Round((double)tongNguoiO / tongSucChua * 100, 1) : 0
            };

            return View(vm);
        }
    }
}