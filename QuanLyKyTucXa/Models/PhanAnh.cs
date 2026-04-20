using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKyTucXa.Models
{
    public class PhanAnh
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string TieuDe { get; set; } = string.Empty;

        [Required]
        public string NoiDung { get; set; } = string.Empty;

        public string? PhanHoi { get; set; }

        public DateTime NgayGui { get; set; } = DateTime.Now;

        public DateTime? NgayXuLy { get; set; }

        public TrangThaiPhanAnh TrangThai { get; set; } = TrangThaiPhanAnh.ChuaXuLy;

        // FK
        public int SinhVienId { get; set; }

        [ForeignKey("SinhVienId")]
        public SinhVien SinhVien { get; set; } = null!;
    }
}