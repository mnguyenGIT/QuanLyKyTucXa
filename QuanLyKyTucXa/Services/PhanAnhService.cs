using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Services
{
    public class PhanAnhService : IPhanAnhService
    {
        private readonly AppDbContext _context;

        public PhanAnhService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PhanAnh>> LayTatCaAsync(TrangThaiPhanAnh? trangThai = null)
        {
            var query = _context.PhanAnhs
                .Include(pa => pa.SinhVien)
                .AsQueryable();

            if (trangThai.HasValue)
                query = query.Where(pa => pa.TrangThai == trangThai.Value);

            return await query.OrderByDescending(pa => pa.NgayGui).ToListAsync();
        }

        public async Task<PhanAnh?> LayTheoIdAsync(int id)
        {
            return await _context.PhanAnhs
                .Include(pa => pa.SinhVien)
                .FirstOrDefaultAsync(pa => pa.Id == id);
        }

        public async Task<bool> GuiPhanAnhAsync(PhanAnh phanAnh)
        {
            try
            {
                phanAnh.NgayGui = DateTime.Now;
                phanAnh.TrangThai = TrangThaiPhanAnh.ChuaXuLy;
                _context.PhanAnhs.Add(phanAnh);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> CapNhatTrangThaiAsync(int id, TrangThaiPhanAnh trangThai, string? phanHoi)
        {
            try
            {
                var phanAnh = await _context.PhanAnhs.FindAsync(id);
                if (phanAnh == null) return false;

                phanAnh.TrangThai = trangThai;
                phanAnh.PhanHoi = phanHoi;
                if (trangThai == TrangThaiPhanAnh.DaXuLy)
                    phanAnh.NgayXuLy = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<List<PhanAnh>> LayTheySinhVienAsync(int sinhVienId)
        {
            return await _context.PhanAnhs
                .Where(pa => pa.SinhVienId == sinhVienId)
                .OrderByDescending(pa => pa.NgayGui)
                .ToListAsync();
        }
    }
}