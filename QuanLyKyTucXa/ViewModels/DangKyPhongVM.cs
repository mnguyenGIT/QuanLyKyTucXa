using System.ComponentModel.DataAnnotations;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.ViewModels
{
    public class DangKyPhongVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui long chon sinh vien")]
        public int SinhVienId { get; set; }

        [Required(ErrorMessage = "Vui long chon phong")]
        public int PhongId { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        public TrangThaiDangKy TrangThai { get; set; } = TrangThaiDangKy.ChoDuyet;

        public string? LyDoTuChoi { get; set; }

        // Hien thi
        public string? TenSinhVien { get; set; }
        public string? MaSV { get; set; }
        public string? MaPhong { get; set; }
        public DateTime NgayDangKy { get; set; }
        public DateTime? NgayDuyet { get; set; }
    }
}