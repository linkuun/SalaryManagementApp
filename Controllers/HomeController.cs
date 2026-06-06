using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;
using SalaryManagementApp.Models.ViewModels;
using SalaryManagementApp.Models;
using Microsoft.AspNetCore.Authorization;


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
            Console.WriteLine("HIT HOME INDEX");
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

            var tongLuongThang = await _db.BangLuongs
                .Where(x =>
                    x.Thang == thangNay &&
                    x.Nam == namNay &&
                    x.TrangThai == TrangThaiBangLuong.DaThanhToan)
                .SumAsync(x => (decimal?)x.ThucLinh) ?? 0;

            var bangLuongChoDuyet = await _db.BangLuongs
                .CountAsync(x => x.TrangThai == TrangThaiBangLuong.ChoDuyet);

            var luongTheoThang = (await _db.BangLuongs
                .Where(x => x.TrangThai == TrangThaiBangLuong.DaThanhToan)
                .GroupBy(x => new { x.Nam, x.Thang })
                .Select(g => new
                {
                    g.Key.Nam,
                    g.Key.Thang,
                    SoTien = g.Sum(x => x.ThucLinh)
                })
                .OrderBy(x => x.Nam)
                .ThenBy(x => x.Thang)
                .Take(6)
                .ToListAsync())
                .Select(x => new LuongThangItem
                {
                    Thang = $"{x.Thang}/{x.Nam}",
                    SoTien = x.SoTien
                })
                .ToList();

            var bangLuongCanDuyet = await _db.BangLuongs
                .Include(x => x.NhanVien)
                .ThenInclude(x => x.PhongBan)
                .Where(x => x.TrangThai == TrangThaiBangLuong.ChoDuyet)
                .OrderByDescending(x => x.NgayTao)
                .Take(5)
                .Select(x => new BangLuongDuyetItem
                {
                    HoTen = x.NhanVien!.HoTen,
                    PhongBan = x.NhanVien.PhongBan!.TenPhongBan,
                    ThucLinh = x.ThucLinh,
                    Thang = $"{x.Thang}/{x.Nam}"
                })
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                TongNhanVien = tongNV,
                NhanVienMoi = nvMoiThang,

                TongLuongThang = tongLuongThang,
                TangLuongPct = 0,

                NgayCongTrungBinh = 0,
                ChenhLechNgayCong = 0,

                BangLuongChoDuyet = bangLuongChoDuyet,

                LuongTheoThang = luongTheoThang,
                LuongTheoPhong = phongBanData,

                NhanVienMoiNhat = nvMoiNhat,
                BangLuongCanDuyet = bangLuongCanDuyet
            };

            return View(vm);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}