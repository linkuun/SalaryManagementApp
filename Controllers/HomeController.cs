using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;
using SalaryManagementApp.Models.ViewModels;

namespace SalaryManagementApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly SalaryDbContext _db;

        public HomeController(SalaryDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var now        = DateTime.Now;
            var thangNay   = now.Month;
            var namNay     = now.Year;

            // ── Stat cards ───────────────────────────────────
            var tongNV     = await _db.NhanViens.CountAsync();
            var nvMoiThang = await _db.NhanViens.CountAsync(x =>
                x.NgayVaoLam.Month == thangNay &&
                x.NgayVaoLam.Year  == namNay);

            // ── Nhân viên mới nhất ───────────────────────────
            var nvMoiNhat = await _db.NhanViens
                .Include(x => x.PhongBan)
                .OrderByDescending(x => x.NgayVaoLam)
                .Take(5)
                .Select(x => new NhanVienMoiItem
                {
                    HoTen      = x.HoTen,
                    MaNV       = x.MaNhanVien,
                    PhongBan   = x.PhongBan != null ? x.PhongBan.TenPhongBan : "--",
                    ChucVu     = x.ChucVu,
                    LuongCoBan = x.LuongCoBan,
                    TrangThai  = x.TrangThai ? "Đang làm" : "Nghỉ việc",
                    NgayVao    = x.NgayVaoLam,
                })
                .ToListAsync();

            // ── Phân bổ theo phòng ban ───────────────────────
            var phongBanData = await _db.PhongBans
                .Include(x => x.NhanViens)
                .Select(x => new LuongPhongItem
                {
                    TenPhong   = x.TenPhongBan,
                    SoNhanVien = x.NhanViens.Count,
                    PhanTram   = tongNV > 0
                        ? (int)Math.Round((double)x.NhanViens.Count / tongNV * 100)
                        : 0,
                })
                .OrderByDescending(x => x.SoNhanVien)
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                TongNhanVien      = tongNV,
                NhanVienMoi       = nvMoiThang,
                TongLuongThang    = 0,       // TODO: sau khi có module Bảng Lương
                TangLuongPct      = 0,
                NgayCongTrungBinh = 0,       // TODO: sau khi có module Chấm Công
                ChenhLechNgayCong = 0,
                BangLuongChoDuyet = 0,       // TODO: sau khi có module Bảng Lương
                LuongTheoThang    = new List<LuongThangItem>(),
                LuongTheoPhong    = phongBanData,
                NhanVienMoiNhat   = nvMoiNhat,
                BangLuongCanDuyet = new List<BangLuongDuyetItem>(),
            };

            return View(vm);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}