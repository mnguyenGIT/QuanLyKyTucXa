using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Services
{
    public interface IPhanAnhService
    {
        Task<List<PhanAnh>> LayTatCaAsync(TrangThaiPhanAnh? trangThai = null);
        Task<PhanAnh?> LayTheoIdAsync(int id);
        Task<bool> GuiPhanAnhAsync(PhanAnh phanAnh);
        Task<bool> CapNhatTrangThaiAsync(int id, TrangThaiPhanAnh trangThai, string? phanHoi);
        Task<List<PhanAnh>> LayTheySinhVienAsync(int sinhVienId);
    }
}