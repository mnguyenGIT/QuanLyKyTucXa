using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Services
{
    public interface IDangKyPhongService
    {
        Task<List<DangKyPhong>> LayTatCaAsync(TrangThaiDangKy? trangThai = null);
        Task<DangKyPhong?> LayTheoIdAsync(int id);
        Task<bool> TaoDangKyAsync(DangKyPhong dangKy);
        Task<bool> DuyetAsync(int id);
        Task<bool> TuChoiAsync(int id, string lyDo);
        Task<bool> HuyAsync(int id);
        Task<List<DangKyPhong>> LayTheySinhVienAsync(int sinhVienId);
        Task<bool> KiemTraDaDangKyAsync(int sinhVienId);
    }
}