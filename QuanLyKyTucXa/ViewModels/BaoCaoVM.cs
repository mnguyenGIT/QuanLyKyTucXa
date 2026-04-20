namespace QuanLyKyTucXa.ViewModels
{
    public class BaoCaoVM
    {
        public string LoaiBaoCao { get; set; } = "thang"; // thang | hocky | nam
        public int Nam { get; set; } = DateTime.Now.Year;
        public int Thang { get; set; } = DateTime.Now.Month;
        public int HocKy { get; set; } = 1;
    }
}