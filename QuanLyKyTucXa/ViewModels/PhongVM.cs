using System.ComponentModel.DataAnnotations;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.ViewModels
{
    public class PhongVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui long nhap ma phong")]
        [MaxLength(20)]
        public string MaPhong { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap tang")]
        [Range(1, 20, ErrorMessage = "Tang phai tu 1 den 20")]
        public int Tang { get; set; }

        [Required(ErrorMessage = "Vui long nhap suc chua")]
        [Range(1, 20, ErrorMessage = "Suc chua phai tu 1 den 20")]
        public int SucChua { get; set; }

        public int SoNguoiHienTai { get; set; } = 0;

        [MaxLength(500)]
        public string? MoTa { get; set; }

        public TrangThaiPhong TrangThai { get; set; } = TrangThaiPhong.ConTrong;
    }
}