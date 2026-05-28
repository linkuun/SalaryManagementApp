namespace SalaryManagementApp.Models.ViewModels
{
    public class DashboardViewModel
    {
        // Stat cards
        public int     TongNhanVien       { get; set; }
        public int     NhanVienMoi        { get; set; }
        public decimal TongLuongThang     { get; set; }
        public decimal TangLuongPct       { get; set; }
        public decimal NgayCongTrungBinh  { get; set; }
        public decimal ChenhLechNgayCong  { get; set; }
        public int     BangLuongChoDuyet  { get; set; }

        // Biểu đồ
        public List<LuongThangItem>    LuongTheoThang    { get; set; } = new();
        public List<LuongPhongItem>    LuongTheoPhong    { get; set; } = new();

        // Bảng
        public List<NhanVienMoiItem>   NhanVienMoiNhat   { get; set; } = new();
        public List<BangLuongDuyetItem> BangLuongCanDuyet { get; set; } = new();
    }

    public class LuongThangItem
    {
        public string  Thang   { get; set; } = "";
        public decimal SoTien  { get; set; }
    }

    public class LuongPhongItem
    {
        public string TenPhong    { get; set; } = "";
        public int    SoNhanVien  { get; set; }
        public int    PhanTram    { get; set; }
    }

    public class NhanVienMoiItem
    {
        public string   HoTen     { get; set; } = "";
        public string   MaNV      { get; set; } = "";
        public string   PhongBan  { get; set; } = "";
        public string   ChucVu    { get; set; } = "";
        public decimal  LuongCoBan { get; set; }
        public string   TrangThai { get; set; } = "";
        public DateTime NgayVao   { get; set; }

        // Lấy 2 ký tự đầu tên để làm avatar
        public string Avatar => string.Join("", HoTen.Split(' ')
            .Where(w => w.Length > 0)
            .TakeLast(2)
            .Select(w => w[0].ToString().ToUpper()));
    }

    public class BangLuongDuyetItem
    {
        public string  HoTen    { get; set; } = "";
        public string  PhongBan { get; set; } = "";
        public string  Thang    { get; set; } = "";
        public decimal ThucLinh { get; set; }
        public string  TrangThai { get; set; } = "";
    }
}