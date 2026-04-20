using QuanLyKyTucXa.ViewModels;

namespace QuanLyKyTucXa.Services
{
    public interface IBaoCaoService
    {
        Task<byte[]> XuatBaoCaoSinhVienAsync();
        Task<byte[]> XuatBaoCaoPhongAsync();
        Task<byte[]> XuatBaoCaoDangKyAsync(BaoCaoVM filter);
        Task<byte[]> XuatBaoCaoTongHopAsync(BaoCaoVM filter);
    }
}