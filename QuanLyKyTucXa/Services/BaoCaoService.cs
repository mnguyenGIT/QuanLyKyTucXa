using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;
using QuanLyKyTucXa.ViewModels;

namespace QuanLyKyTucXa.Services
{
    public class BaoCaoService : IBaoCaoService
    {
        private readonly AppDbContext _context;

        public BaoCaoService(AppDbContext context)
        {
            _context = context;
        }

        // Bao cao danh sach sinh vien
        public async Task<byte[]> XuatBaoCaoSinhVienAsync()
        {
            var danhSach = await _context.SinhViens
                .OrderBy(sv => sv.HoTen)
                .ToListAsync();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Danh Sach Sinh Vien");

            // Tieu de
            ws.Cell(1, 1).Value = "DANH SACH SINH VIEN KY TUC XA";
            ws.Range(1, 1, 1, 7).Merge()
                .Style.Font.Bold = true;
            ws.Range(1, 1, 1, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(1, 1, 1, 7).Style.Font.FontSize = 14;

            ws.Cell(2, 1).Value = $"Ngay xuat: {DateTime.Now:dd/MM/yyyy HH:mm}";
            ws.Range(2, 1, 2, 7).Merge();

            // Header
            var headers = new[] { "STT", "Ma SV", "Ho Ten", "Lop", "Khoa", "So Dien Thoai", "Ngay Tao" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(4, i + 1).Value = headers[i];
            }

            var headerRange = ws.Range(4, 1, 4, 7);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            // Du lieu
            int row = 5;
            int stt = 1;
            foreach (var sv in danhSach)
            {
                ws.Cell(row, 1).Value = stt++;
                ws.Cell(row, 2).Value = sv.MaSV;
                ws.Cell(row, 3).Value = sv.HoTen;
                ws.Cell(row, 4).Value = sv.Lop;
                ws.Cell(row, 5).Value = sv.Khoa ?? "-";
                ws.Cell(row, 6).Value = sv.SoDienThoai ?? "-";
                ws.Cell(row, 7).Value = sv.NgayTao.ToString("dd/MM/yyyy");

                var rowRange = ws.Range(row, 1, row, 7);
                rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                if (row % 2 == 0)
                    rowRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBF3FB");

                row++;
            }

            // Tong so
            ws.Cell(row + 1, 1).Value = $"Tong so: {danhSach.Count} sinh vien";
            ws.Cell(row + 1, 1).Style.Font.Bold = true;

            ws.Columns().AdjustToContents();
            ws.Column(1).Width = 6;

            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            return stream.ToArray();
        }

        // Bao cao danh sach phong
        public async Task<byte[]> XuatBaoCaoPhongAsync()
        {
            var danhSach = await _context.Phongs
                .OrderBy(p => p.Tang).ThenBy(p => p.MaPhong)
                .ToListAsync();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Danh Sach Phong");

            ws.Cell(1, 1).Value = "DANH SACH PHONG KY TUC XA";
            ws.Range(1, 1, 1, 7).Merge().Style.Font.Bold = true;
            ws.Range(1, 1, 1, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(1, 1, 1, 7).Style.Font.FontSize = 14;
            ws.Cell(2, 1).Value = $"Ngay xuat: {DateTime.Now:dd/MM/yyyy HH:mm}";
            ws.Range(2, 1, 2, 7).Merge();

            var headers = new[] { "STT", "Ma Phong", "Tang", "Suc Chua", "So Nguoi", "Con Trong", "Trang Thai" };
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(4, i + 1).Value = headers[i];

            var headerRange = ws.Range(4, 1, 4, 7);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            int row = 5, stt = 1;
            foreach (var p in danhSach)
            {
                ws.Cell(row, 1).Value = stt++;
                ws.Cell(row, 2).Value = p.MaPhong;
                ws.Cell(row, 3).Value = $"Tang {p.Tang}";
                ws.Cell(row, 4).Value = p.SucChua;
                ws.Cell(row, 5).Value = p.SoNguoiHienTai;
                ws.Cell(row, 6).Value = p.SoChoTrong;
                ws.Cell(row, 7).Value = p.TrangThai.ToString();

                var rowRange = ws.Range(row, 1, row, 7);
                rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                // Mau theo trang thai
                var fillColor = p.TrangThai switch
                {
                    TrangThaiPhong.ConTrong => XLColor.FromHtml("#E2EFDA"),
                    TrangThaiPhong.DayPhong => XLColor.FromHtml("#FCE4D6"),
                    TrangThaiPhong.DangSuaChua => XLColor.FromHtml("#FFF2CC"),
                    _ => XLColor.FromHtml("#F2F2F2")
                };
                rowRange.Style.Fill.BackgroundColor = fillColor;
                row++;
            }

            ws.Cell(row + 1, 1).Value = $"Tong so: {danhSach.Count} phong";
            ws.Cell(row + 1, 1).Style.Font.Bold = true;
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            return stream.ToArray();
        }

        // Bao cao dang ky phong theo thoi gian
        public async Task<byte[]> XuatBaoCaoDangKyAsync(BaoCaoVM filter)
        {
            var query = _context.DangKyPhongs
                .Include(dk => dk.SinhVien)
                .Include(dk => dk.Phong)
                .AsQueryable();

            query = LocTheoThoiGian(query, filter);

            var danhSach = await query.OrderByDescending(dk => dk.NgayDangKy).ToListAsync();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Dang Ky Phong");

            var tieuDe = $"BAO CAO DANG KY PHONG — {LayTenKy(filter)}";
            ws.Cell(1, 1).Value = tieuDe;
            ws.Range(1, 1, 1, 7).Merge().Style.Font.Bold = true;
            ws.Range(1, 1, 1, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Range(1, 1, 1, 7).Style.Font.FontSize = 14;
            ws.Cell(2, 1).Value = $"Ngay xuat: {DateTime.Now:dd/MM/yyyy HH:mm}";
            ws.Range(2, 1, 2, 7).Merge();

            var headers = new[] { "STT", "Ma SV", "Ho Ten", "Phong", "Ngay Dang Ky", "Ngay Duyet", "Trang Thai" };
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(4, i + 1).Value = headers[i];

            var headerRange = ws.Range(4, 1, 4, 7);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            int row = 5, stt = 1;
            foreach (var dk in danhSach)
            {
                ws.Cell(row, 1).Value = stt++;
                ws.Cell(row, 2).Value = dk.SinhVien?.MaSV;
                ws.Cell(row, 3).Value = dk.SinhVien?.HoTen;
                ws.Cell(row, 4).Value = dk.Phong?.MaPhong;
                ws.Cell(row, 5).Value = dk.NgayDangKy.ToString("dd/MM/yyyy");
                ws.Cell(row, 6).Value = dk.NgayDuyet?.ToString("dd/MM/yyyy") ?? "-";
                ws.Cell(row, 7).Value = dk.TrangThai.ToString();

                var rowRange = ws.Range(row, 1, row, 7);
                rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                if (row % 2 == 0)
                    rowRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBF3FB");
                row++;
            }

            ws.Cell(row + 1, 1).Value = $"Tong so: {danhSach.Count} dang ky";
            ws.Cell(row + 1, 1).Style.Font.Bold = true;
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            return stream.ToArray();
        }

        // Bao cao tong hop
        public async Task<byte[]> XuatBaoCaoTongHopAsync(BaoCaoVM filter)
        {
            using var wb = new XLWorkbook();

            // Sheet 1: Tong hop
            var ws1 = wb.Worksheets.Add("Tong Hop");
            var tieuDe = $"BAO CAO TONG HOP — {LayTenKy(filter)}";
            ws1.Cell(1, 1).Value = tieuDe;
            ws1.Range(1, 1, 1, 3).Merge().Style.Font.Bold = true;
            ws1.Range(1, 1, 1, 3).Style.Font.FontSize = 14;
            ws1.Cell(2, 1).Value = $"Ngay xuat: {DateTime.Now:dd/MM/yyyy HH:mm}";
            ws1.Range(2, 1, 2, 3).Merge();

            // Thong ke sinh vien
            var tongSV = await _context.SinhViens.CountAsync();
            var tongPhong = await _context.Phongs.CountAsync();
            var phongTrong = await _context.Phongs.CountAsync(p => p.TrangThai == TrangThaiPhong.ConTrong);
            var tongSucChua = await _context.Phongs.SumAsync(p => p.SucChua);
            var tongNguoiO = await _context.Phongs.SumAsync(p => p.SoNguoiHienTai);

            var queryDK = _context.DangKyPhongs.AsQueryable();
            queryDK = LocTheoThoiGian(queryDK, filter);
            var dkDaDuyet = await queryDK.CountAsync(dk => dk.TrangThai == TrangThaiDangKy.DaDuyet);
            var dkChoDuyet = await queryDK.CountAsync(dk => dk.TrangThai == TrangThaiDangKy.ChoDuyet);

            var queryPA = _context.PhanAnhs.AsQueryable();
            queryPA = LocPhanAnhTheoThoiGian(queryPA, filter);
            var paDaXuLy = await queryPA.CountAsync(pa => pa.TrangThai == TrangThaiPhanAnh.DaXuLy);
            var paChuaXuLy = await queryPA.CountAsync(pa => pa.TrangThai == TrangThaiPhanAnh.ChuaXuLy);

            double tyLe = tongSucChua > 0 ? Math.Round((double)tongNguoiO / tongSucChua * 100, 1) : 0;

            var thongKe = new[]
            {
                new { MucTieu = "Tong so sinh vien", GiaTri = tongSV.ToString(), GhiChu = "" },
                new { MucTieu = "Tong so phong", GiaTri = tongPhong.ToString(), GhiChu = $"{phongTrong} phong con trong" },
                new { MucTieu = "Ty le lap day", GiaTri = $"{tyLe}%", GhiChu = $"{tongNguoiO}/{tongSucChua} nguoi" },
                new { MucTieu = "Dang ky da duyet", GiaTri = dkDaDuyet.ToString(), GhiChu = $"{dkChoDuyet} dang cho duyet" },
                new { MucTieu = "Phan anh da xu ly", GiaTri = paDaXuLy.ToString(), GhiChu = $"{paChuaXuLy} chua xu ly" },
            };

            ws1.Cell(4, 1).Value = "Muc Tieu";
            ws1.Cell(4, 2).Value = "Gia Tri";
            ws1.Cell(4, 3).Value = "Ghi Chu";
            var h1 = ws1.Range(4, 1, 4, 3);
            h1.Style.Font.Bold = true;
            h1.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
            h1.Style.Font.FontColor = XLColor.White;
            h1.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            int row = 5;
            foreach (var tk in thongKe)
            {
                ws1.Cell(row, 1).Value = tk.MucTieu;
                ws1.Cell(row, 2).Value = tk.GiaTri;
                ws1.Cell(row, 3).Value = tk.GhiChu;
                ws1.Range(row, 1, row, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws1.Range(row, 1, row, 3).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                if (row % 2 == 0)
                    ws1.Range(row, 1, row, 3).Style.Fill.BackgroundColor = XLColor.FromHtml("#EBF3FB");
                row++;
            }
            ws1.Columns().AdjustToContents();

            // Sheet 2: Dang ky trong ky
            var ws2 = wb.Worksheets.Add("Dang Ky Phong");
            var dsDangKy = await LocTheoThoiGian(
                _context.DangKyPhongs.Include(dk => dk.SinhVien).Include(dk => dk.Phong),
                filter).OrderByDescending(dk => dk.NgayDangKy).ToListAsync();

            ws2.Cell(1, 1).Value = "DANG KY PHONG TRONG KY";
            ws2.Range(1, 1, 1, 6).Merge().Style.Font.Bold = true;
            ws2.Range(1, 1, 1, 6).Style.Font.FontSize = 13;

            var h2 = new[] { "STT", "Ma SV", "Ho Ten", "Phong", "Ngay Dang Ky", "Trang Thai" };
            for (int i = 0; i < h2.Length; i++) ws2.Cell(3, i + 1).Value = h2[i];
            var hr2 = ws2.Range(3, 1, 3, 6);
            hr2.Style.Font.Bold = true;
            hr2.Style.Fill.BackgroundColor = XLColor.FromHtml("#4472C4");
            hr2.Style.Font.FontColor = XLColor.White;
            hr2.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            int r2 = 4, s2 = 1;
            foreach (var dk in dsDangKy)
            {
                ws2.Cell(r2, 1).Value = s2++;
                ws2.Cell(r2, 2).Value = dk.SinhVien?.MaSV;
                ws2.Cell(r2, 3).Value = dk.SinhVien?.HoTen;
                ws2.Cell(r2, 4).Value = dk.Phong?.MaPhong;
                ws2.Cell(r2, 5).Value = dk.NgayDangKy.ToString("dd/MM/yyyy");
                ws2.Cell(r2, 6).Value = dk.TrangThai.ToString();
                var rr = ws2.Range(r2, 1, r2, 6);
                rr.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                rr.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                if (r2 % 2 == 0) rr.Style.Fill.BackgroundColor = XLColor.FromHtml("#EBF3FB");
                r2++;
            }
            ws2.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            return stream.ToArray();
        }

        // Helper: loc theo thoi gian cho DangKyPhong
        private IQueryable<DangKyPhong> LocTheoThoiGian(IQueryable<DangKyPhong> query, BaoCaoVM filter)
        {
            return filter.LoaiBaoCao switch
            {
                "thang" => query.Where(dk => dk.NgayDangKy.Month == filter.Thang && dk.NgayDangKy.Year == filter.Nam),
                "hocky" => filter.HocKy == 1
                    ? query.Where(dk => dk.NgayDangKy.Month >= 9 && dk.NgayDangKy.Year == filter.Nam)
                    : query.Where(dk => dk.NgayDangKy.Month >= 1 && dk.NgayDangKy.Month <= 6 && dk.NgayDangKy.Year == filter.Nam),
                "nam" => query.Where(dk => dk.NgayDangKy.Year == filter.Nam),
                _ => query
            };
        }

        // Helper: loc theo thoi gian cho PhanAnh
        private IQueryable<PhanAnh> LocPhanAnhTheoThoiGian(IQueryable<PhanAnh> query, BaoCaoVM filter)
        {
            return filter.LoaiBaoCao switch
            {
                "thang" => query.Where(pa => pa.NgayGui.Month == filter.Thang && pa.NgayGui.Year == filter.Nam),
                "hocky" => filter.HocKy == 1
                    ? query.Where(pa => pa.NgayGui.Month >= 9 && pa.NgayGui.Year == filter.Nam)
                    : query.Where(pa => pa.NgayGui.Month >= 1 && pa.NgayGui.Month <= 6 && pa.NgayGui.Year == filter.Nam),
                "nam" => query.Where(pa => pa.NgayGui.Year == filter.Nam),
                _ => query
            };
        }

        private string LayTenKy(BaoCaoVM filter) => filter.LoaiBaoCao switch
        {
            "thang" => $"THANG {filter.Thang}/{filter.Nam}",
            "hocky" => $"HOC KY {filter.HocKy} NAM {filter.Nam}",
            "nam" => $"NAM {filter.Nam}",
            _ => ""
        };
    }
}