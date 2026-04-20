using System.ComponentModel.DataAnnotations;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.ViewModels
{
    public class PhanAnhVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui long nhap tieu de")]
        [MaxLength(200)]
        public string TieuDe { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap noi dung")]
        public string NoiDung { get; set; } = string.Empty;

        public int SinhVienId { get; set; }
        public string? PhanHoi { get; set; }
        public TrangThaiPhanAnh TrangThai { get; set; }

        // Hien thi
        public string? TenSinhVien { get; set; }
        public DateTime NgayGui { get; set; }
        public DateTime? NgayXuLy { get; set; }
    }
}