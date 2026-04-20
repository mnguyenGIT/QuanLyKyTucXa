using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Services
{
    public interface ISinhVienService
    {
        Task<List<SinhVien>> LayTatCaAsync(string? tuKhoa = null);
        Task<SinhVien?> LayTheoIdAsync(int id);
        Task<bool> ThemMoiAsync(SinhVien sinhVien);
        Task<bool> CapNhatAsync(SinhVien sinhVien);
        Task<bool> XoaAsync(int id);
        Task<bool> KiemTraMaSVTonTaiAsync(string maSV, int? idBoQua = null);
    }
}