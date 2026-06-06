using SalaryManagementApp.Models;

namespace SalaryManagementApp.Models.ViewModels
{
    public class BangLuongIndexViewModel
    {
        public int     Thang      { get; set; }
        public int     Nam        { get; set; }
        public string? TrangThai  { get; set; }
        public int?    PhongBanId { get; set; }

        public List<BangLuong> BangLuongs { get; set; } = new();
        public List<PhongBan>  PhongBans  { get; set; } = new();

        // Thống kê
        public decimal TongThucLinh  { get; set; }
        public decimal TongLuongCB   { get; set; }
        public int     SoChoDuyet    { get; set; }
        public int     SoDaDuyet     { get; set; }
        public int     SoDaThanhToan { get; set; }
        public bool    DaCoThang     { get; set; }

        public string TenThang => $"Tháng {Thang:D2}/{Nam}";

        public int TongNhanVien => BangLuongs.Count;

        // Điều hướng tháng
        public (int Thang, int Nam) ThangTruoc =>
            Thang == 1 ? (12, Nam - 1) : (Thang - 1, Nam);
        public (int Thang, int Nam) ThangSau =>
            Thang == 12 ? (1, Nam + 1) : (Thang + 1, Nam);
    }
}