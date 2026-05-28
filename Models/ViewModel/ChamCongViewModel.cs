using SalaryManagementApp.Models;

namespace SalaryManagementApp.Models.ViewModels
{
    // ── INDEX ─────────────────────────────────────────────────
    public class ChamCongIndexViewModel
    {
        public int  Thang            { get; set; }
        public int  Nam              { get; set; }
        public int? PhongBanId       { get; set; }
        public int  SoNgayTrongThang { get; set; }
        public int  NgayChuanThang   { get; set; }

        public List<ChamCongRowItem> Rows      { get; set; } = new();
        public List<PhongBan>        PhongBans { get; set; } = new();

        // Thống kê
        public int     TongNVChuaCC { get; set; }
        public decimal TBNgayCong   { get; set; }
        public int     TongNgayPhep { get; set; }
        public int     TongVang     { get; set; }

        // Helper: danh sách ngày trong tháng (bỏ CN)
        public List<(int Ngay, DayOfWeek Thu)> NgaysTrongThang =>
            Enumerable.Range(1, SoNgayTrongThang)
                .Select(d => (d, new DateTime(Nam, Thang, d).DayOfWeek))
                .Where(x => x.DayOfWeek != DayOfWeek.Sunday)
                .ToList();

        public string TenThang => $"Tháng {Thang:D2}/{Nam}";
    }

    // ── ROW ───────────────────────────────────────────────────
    public class ChamCongRowItem
    {
        public int    NhanVienId      { get; set; }
        public string HoTen           { get; set; } = "";
        public string MaNV            { get; set; } = "";
        public string PhongBan        { get; set; } = "";
        public int    NgayCong        { get; set; }
        public int    NgayPhep        { get; set; }
        public int    NgayKhongLuong  { get; set; }
        public int    NgayVang        { get; set; }

        // Key: ngày, Value: loại ngày
        public Dictionary<int, LoaiNgay> ChamCongTheoNgay { get; set; } = new();

        public string Initials => string.Join("",
            HoTen.Split(' ').Where(w => w.Length > 0).TakeLast(2)
                 .Select(w => w[0].ToString().ToUpper()));
    }

    // ── REQUEST LƯU ──────────────────────────────────────────
    public class ChamCongLuuRequest
    {
        public int    NhanVienId { get; set; }
        public int    Thang      { get; set; }
        public int    Nam        { get; set; }
        public Dictionary<string, string>? ChamCong { get; set; }
    }
}