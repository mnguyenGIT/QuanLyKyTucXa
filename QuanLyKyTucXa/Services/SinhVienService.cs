using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Services
{
    public class SinhVienService : ISinhVienService
    {
        private readonly AppDbContext _context;

        public SinhVienService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SinhVien>> LayTatCaAsync(string? tuKhoa = null)
        {
            var query = _context.SinhViens.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.ToLower();
                query = query.Where(sv =>
                    sv.MaSV.ToLower().Contains(tuKhoa) ||
                    sv.HoTen.ToLower().Contains(tuKhoa) ||
                    sv.Lop.ToLower().Contains(tuKhoa) ||
                    (sv.SoDienThoai != null && sv.SoDienThoai.Contains(tuKhoa))
                );
            }

            return await query.OrderBy(sv => sv.HoTen).ToListAsync();
        }

        public async Task<SinhVien?> LayTheoIdAsync(int id)
        {
            return await _context.SinhViens.FindAsync(id);
        }

        public async Task<bool> ThemMoiAsync(SinhVien sinhVien)
        {
            try
            {
                _context.SinhViens.Add(sinhVien);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> CapNhatAsync(SinhVien sinhVien)
        {
            try
            {
                _context.SinhViens.Update(sinhVien);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> XoaAsync(int id)
        {
            try
            {
                var sinhVien = await _context.SinhViens.FindAsync(id);
                if (sinhVien == null) return false;

                _context.SinhViens.Remove(sinhVien);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> KiemTraMaSVTonTaiAsync(string maSV, int? idBoQua = null)
        {
            return await _context.SinhViens.AnyAsync(sv =>
                sv.MaSV == maSV && sv.Id != idBoQua);
        }
    }
}