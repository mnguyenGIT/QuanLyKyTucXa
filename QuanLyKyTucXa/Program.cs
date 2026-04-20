using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;
using QuanLyKyTucXa.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Ket noi database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("KetNoiMacDinh")));

// 2. Cau hinh Identity
builder.Services.AddIdentity<NguoiDung, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// 3. Cau hinh cookie dang nhap
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/TaiKhoan/DangNhap";
    options.AccessDeniedPath = "/TaiKhoan/TuChoiTruyCap";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});

// 4. MVC
builder.Services.AddControllersWithViews();
// Dang ky Services
builder.Services.AddScoped<ISinhVienService, SinhVienService>();
builder.Services.AddScoped<IPhongService, PhongService>();
builder.Services.AddScoped<IDangKyPhongService, DangKyPhongService>();
builder.Services.AddScoped<IPhanAnhService, PhanAnhService>();
builder.Services.AddScoped<IBaoCaoService, BaoCaoService>();

var app = builder.Build();

// 5. Seed du lieu mau
using (var scope = app.Services.CreateScope())
{
    await DuLieuMau.KhoiTaoAsync(scope.ServiceProvider);
}

// 6. Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// 7. Route mac dinh
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=Index}/{id?}");

app.Run();