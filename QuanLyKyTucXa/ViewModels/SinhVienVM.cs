using System.ComponentModel.DataAnnotations;

namespace QuanLyKyTucXa.ViewModels
{
    public class SinhVienVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui long nhap ma sinh vien")]
        [MaxLength(20, ErrorMessage = "Ma sinh vien toi da 20 ky tu")]
        public string MaSV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap ho ten")]
        [MaxLength(100, ErrorMessage = "Ho ten toi da 100 ky tu")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap lop")]
        [MaxLength(20, ErrorMessage = "Lop toi da 20 ky tu")]
        public string Lop { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Khoa { get; set; }

        [MaxLength(15)]
        [Phone(ErrorMessage = "So dien thoai khong hop le")]
        public string? SoDienThoai { get; set; }

        [MaxLength(200)]
        public string? DiaChi { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}