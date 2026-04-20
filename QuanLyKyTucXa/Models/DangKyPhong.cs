using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKyTucXa.Models
{
    public class DangKyPhong
    {
        [Authorize]
        public class DangKyPhongController : Controller;

        public int Id { get; set; }
        public DateTime NgayDangKy { get; set; } = DateTime.Now;

        public DateTime? NgayDuyet { get; set; }

        [MaxLength(500)]
        public string? GhiChu { get; set; }

        [MaxLength(500)]
        public string? LyDoTuChoi { get; set; }

        public TrangThaiDangKy TrangThai { get; set; } = TrangThaiDangKy.ChoDuyet;

        // FK
        public int SinhVienId { get; set; }

        [ForeignKey("SinhVienId")]
        public SinhVien SinhVien { get; set; } = null!;

        public int PhongId { get; set; }

        [ForeignKey("PhongId")]
        public Phong Phong { get; set; } = null!;
    }
}