using System.ComponentModel.DataAnnotations;

namespace QuanLyKyTucXa.ViewModels
{
    public class TaoTaiKhoanVM
    {
        [Required(ErrorMessage = "Vui long chon sinh vien")]
        public int SinhVienId { get; set; }

        [Required(ErrorMessage = "Vui long nhap email")]
        [EmailAddress(ErrorMessage = "Email khong hop le")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap mat khau")]
        [MinLength(6, ErrorMessage = "Mat khau toi thieu 6 ky tu")]
        public string MatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap lai mat khau")]
        [Compare("MatKhau", ErrorMessage = "Mat khau nhap lai khong khop")]
        public string XacNhanMatKhau { get; set; } = string.Empty;
    }
}