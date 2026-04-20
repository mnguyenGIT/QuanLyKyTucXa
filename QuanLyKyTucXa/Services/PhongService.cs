using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Services
{
    public class PhongService : IPhongService
    {
        private readonly AppDbContext _context;

        public PhongService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Phong>> LayTatCaAsync(string? tuKhoa = null, TrangThaiPhong? trangThai = null)
        {
            var query = _context.Phongs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(p => p.MaPhong.ToLower().Contains(tuKhoa.ToLower()));

            if (trangThai.HasValue)
                query = query.Where(p => p.TrangThai == trangThai.Value);

            return await query.OrderBy(p => p.Tang).ThenBy(p => p.MaPhong).ToListAsync();
        }

        public async Task<Phong?> LayTheoIdAsync(int id)
        {
            return await _context.Phongs.FindAsync(id);
        }

        public async Task<bool> ThemMoiAsync(Phong phong)
        {
            try
            {
                _context.Phongs.Add(phong);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> CapNhatAsync(Phong phong)
        {
            try
            {
                _context.Phongs.Update(phong);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> XoaAsync(int id)
        {
            try
            {
                var phong = await _context.Phongs.FindAsync(id);
                if (phong == null) return false;
                _context.Phongs.Remove(phong);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> KiemTraMaPhongTonTaiAsync(string maPhong, int? idBoQua = null)
        {
            return await _context.Phongs.AnyAsync(p =>
                p.MaPhong == maPhong && p.Id != idBoQua);
        }

        public async Task<List<Phong>> LayPhongConTrongAsync()
        {
            return await _context.Phongs
                .Where(p => p.TrangThai == TrangThaiPhong.ConTrong && p.SoNguoiHienTai < p.SucChua)
                .OrderBy(p => p.MaPhong)
                .ToListAsync();
        }
    }
}