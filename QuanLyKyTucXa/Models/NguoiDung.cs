using Microsoft.AspNetCore.Identity;

namespace QuanLyKyTucXa.Models
{
    public class NguoiDung : IdentityUser
    {
        public string HoTen { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Navigation
        public SinhVien? SinhVien { get; set; }
    }
}