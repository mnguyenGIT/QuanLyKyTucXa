using System.ComponentModel.DataAnnotations;

namespace QuanLyKyTucXa.Models
{
    public class Phong
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string MaPhong { get; set; } = string.Empty;

        [Required]
        public int Tang { get; set; }

        [Required]
        public int SucChua { get; set; }

        public int SoNguoiHienTai { get; set; } = 0;

        [MaxLength(500)]
        public string? MoTa { get; set; }

        public TrangThaiPhong TrangThai { get; set; } = TrangThaiPhong.ConTrong;

        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Computed — không lưu vào DB
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public int SoChoTrong => SucChua - SoNguoiHienTai;

        // Navigation
        public ICollection<DangKyPhong> DanhSachDangKy { get; set; } = new List<DangKyPhong>();
    }
}