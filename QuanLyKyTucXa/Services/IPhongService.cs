using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Services
{
    public interface IPhongService
    {
        Task<List<Phong>> LayTatCaAsync(string? tuKhoa = null, TrangThaiPhong? trangThai = null);
        Task<Phong?> LayTheoIdAsync(int id);
        Task<bool> ThemMoiAsync(Phong phong);
        Task<bool> CapNhatAsync(Phong phong);
        Task<bool> XoaAsync(int id);
        Task<bool> KiemTraMaPhongTonTaiAsync(string maPhong, int? idBoQua = null);
        Task<List<Phong>> LayPhongConTrongAsync();
    }
}