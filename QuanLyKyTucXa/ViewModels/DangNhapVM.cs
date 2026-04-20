using System.ComponentModel.DataAnnotations;

namespace QuanLyKyTucXa.ViewModels
{
    public class DangNhapVM
    {
        [Required(ErrorMessage = "Vui long nhap email")]
        [EmailAddress(ErrorMessage = "Email khong hop le")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui long nhap mat khau")]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; } = string.Empty;

        public bool GhiNhoToi { get; set; } = false;
    }
}