using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Services
{
    public class DangKyPhongService : IDangKyPhongService
    {
        private readonly AppDbContext _context;

        public DangKyPhongService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DangKyPhong>> LayTatCaAsync(TrangThaiDangKy? trangThai = null)
        {
            var query = _context.DangKyPhongs
                .Include(dk => dk.SinhVien)
                .Include(dk => dk.Phong)
                .AsQueryable();

            if (trangThai.HasValue)
                query = query.Where(dk => dk.TrangThai == trangThai.Value);

            return await query.OrderByDescending(dk => dk.NgayDangKy).ToListAsync();
        }

        public async Task<DangKyPhong?> LayTheoIdAsync(int id)
        {
            return await _context.DangKyPhongs
                .Include(dk => dk.SinhVien)
                .Include(dk => dk.Phong)
                .FirstOrDefaultAsync(dk => dk.Id == id);
        }

        public async Task<bool> TaoDangKyAsync(DangKyPhong dangKy)
        {
            try
            {
                dangKy.NgayDangKy = DateTime.Now;
                dangKy.TrangThai = TrangThaiDangKy.ChoDuyet;
                _context.DangKyPhongs.Add(dangKy);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> DuyetAsync(int id)
        {
            try
            {
                var dangKy = await _context.DangKyPhongs
                    .Include(dk => dk.Phong)
                    .FirstOrDefaultAsync(dk => dk.Id == id);

                if (dangKy == null) return false;

                dangKy.TrangThai = TrangThaiDangKy.DaDuyet;
                dangKy.NgayDuyet = DateTime.Now;

                // Cap nhat so nguoi trong phong
                if (dangKy.Phong != null)
                {
                    dangKy.Phong.SoNguoiHienTai++;
                    if (dangKy.Phong.SoNguoiHienTai >= dangKy.Phong.SucChua)
                        dangKy.Phong.TrangThai = TrangThaiPhong.DayPhong;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> TuChoiAsync(int id, string lyDo)
        {
            try
            {
                var dangKy = await _context.DangKyPhongs.FindAsync(id);
                if (dangKy == null) return false;

                dangKy.TrangThai = TrangThaiDangKy.TuChoi;
                dangKy.LyDoTuChoi = lyDo;
                dangKy.NgayDuyet = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> HuyAsync(int id)
        {
            try
            {
                var dangKy = await _context.DangKyPhongs
                    .Include(dk => dk.Phong)
                    .FirstOrDefaultAsync(dk => dk.Id == id);

                if (dangKy == null) return false;

                // Neu da duyet thi giam so nguoi phong lai
                if (dangKy.TrangThai == TrangThaiDangKy.DaDuyet && dangKy.Phong != null)
                {
                    dangKy.Phong.SoNguoiHienTai = Math.Max(0, dangKy.Phong.SoNguoiHienTai - 1);
                    if (dangKy.Phong.TrangThai == TrangThaiPhong.DayPhong)
                        dangKy.Phong.TrangThai = TrangThaiPhong.ConTrong;
                }

                dangKy.TrangThai = TrangThaiDangKy.DaHuy;
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<List<DangKyPhong>> LayTheySinhVienAsync(int sinhVienId)
        {
            return await _context.DangKyPhongs
                .Include(dk => dk.Phong)
                .Where(dk => dk.SinhVienId == sinhVienId)
                .OrderByDescending(dk => dk.NgayDangKy)
                .ToListAsync();
        }

        public async Task<bool> KiemTraDaDangKyAsync(int sinhVienId)
        {
            return await _context.DangKyPhongs.AnyAsync(dk =>
                dk.SinhVienId == sinhVienId &&
                (dk.TrangThai == TrangThaiDangKy.ChoDuyet || dk.TrangThai == TrangThaiDangKy.DaDuyet));
        }
    }
}