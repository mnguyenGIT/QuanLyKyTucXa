using Microsoft.AspNetCore.Identity;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Data
{
    public static class DuLieuMau
    {
        public static async Task KhoiTaoAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<NguoiDung>>();

            // Tao role neu chua co
            string[] dsRole = { "Admin", "SinhVien" };
            foreach (var role in dsRole)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Tao tai khoan admin mac dinh neu chua co
            string emailAdmin = "admin@ktx.edu.vn";
            var adminTonTai = await userManager.FindByEmailAsync(emailAdmin);

            if (adminTonTai == null)
            {
                var admin = new NguoiDung
                {
                    UserName = emailAdmin,
                    Email = emailAdmin,
                    HoTen = "Quan Tri Vien",
                    EmailConfirmed = true,
                    IsActive = true
                };

                var ketQua = await userManager.CreateAsync(admin, "Admin@123456");
                if (ketQua.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}