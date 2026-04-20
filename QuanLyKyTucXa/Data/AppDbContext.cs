using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Data
{
    public class AppDbContext : IdentityDbContext<NguoiDung>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<Phong> Phongs { get; set; }
        public DbSet<DangKyPhong> DangKyPhongs { get; set; }
        public DbSet<PhanAnh> PhanAnhs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<NguoiDung>().ToTable("NguoiDungs");

            builder.Entity<SinhVien>()
                .HasOne(sv => sv.NguoiDung)
                .WithOne(nd => nd.SinhVien)
                .HasForeignKey<SinhVien>(sv => sv.NguoiDungId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<DangKyPhong>()
                .HasOne(dk => dk.SinhVien)
                .WithMany(sv => sv.DanhSachDangKy)
                .HasForeignKey(dk => dk.SinhVienId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<DangKyPhong>()
                .HasOne(dk => dk.Phong)
                .WithMany(p => p.DanhSachDangKy)
                .HasForeignKey(dk => dk.PhongId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<PhanAnh>()
                .HasOne(pa => pa.SinhVien)
                .WithMany(sv => sv.DanhSachPhanAnh)
                .HasForeignKey(pa => pa.SinhVienId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SinhVien>()
                .HasIndex(sv => sv.MaSV)
                .IsUnique();

            builder.Entity<Phong>()
                .HasIndex(p => p.MaPhong)
                .IsUnique();
        }
    }
}