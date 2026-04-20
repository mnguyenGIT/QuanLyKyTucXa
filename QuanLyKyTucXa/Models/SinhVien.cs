using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKyTucXa.Models
{
    public class SinhVien
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string MaSV { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Lop { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Khoa { get; set; }

        [MaxLength(15)]
        public string? SoDienThoai { get; set; }

        [MaxLength(200)]
        public string? DiaChi { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        // FK toi NguoiDung
        public string? NguoiDungId { get; set; }

        [ForeignKey("NguoiDungId")]
        public NguoiDung? NguoiDung { get; set; }

        // Navigation
        public ICollection<DangKyPhong> DanhSachDangKy { get; set; } = new List<DangKyPhong>();
        public ICollection<PhanAnh> DanhSachPhanAnh { get; set; } = new List<PhanAnh>();
    }
}