using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;
using SalaryManagementApp.Models;
using SalaryManagementApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace SalaryManagementApp.Controllers
{
    public class BangLuongController : Controller
    {
        private readonly SalaryDbContext _db;
        private const int NGAY_CHUAN   = 26;
        private const decimal BHXH_PCT = 0.08m;
        private const decimal GIAM_TRU_BAN_THAN = 11_000_000m;

        public BangLuongController(SalaryDbContext db)
        {
            _db = db;
        }

        // ── DANH SÁCH ────────────────────────────────────────
        public async Task<IActionResult> Index(int? thang, int? nam, string? trangThai, int? phongBanId, string? search)
        {
            var now  = DateTime.Now;
            thang  ??= now.Month;
            nam    ??= now.Year;

            var query = _db.BangLuongs
                .Include(x => x.NhanVien).ThenInclude(x => x!.PhongBan)
                .Where(x => x.Thang == thang && x.Nam == nam)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x =>
                    x.NhanVien!.HoTen.Contains(search) ||
                    x.NhanVien!.MaNhanVien.Contains(search));

            ViewBag.Search = search;

            if (!string.IsNullOrEmpty(trangThai) && Enum.TryParse<TrangThaiBangLuong>(trangThai, out var tt))
                query = query.Where(x => x.TrangThai == tt);

            if (phongBanId.HasValue)
                query = query.Where(x => x.NhanVien!.PhongBanId == phongBanId);

            var items = await query
                .OrderBy(x => x.NhanVien!.PhongBan!.TenPhongBan)
                .ThenBy(x => x.NhanVien!.HoTen)
                .ToListAsync();

            var vm = new BangLuongIndexViewModel
            {
                Thang       = thang.Value,
                Nam         = nam.Value,
                TrangThai   = trangThai,
                PhongBanId  = phongBanId,
                BangLuongs  = items,
                PhongBans   = await _db.PhongBans.OrderBy(x => x.TenPhongBan).ToListAsync(),

                // Thống kê
                TongThucLinh    = items.Sum(x => x.ThucLinh),
                TongLuongCB     = items.Sum(x => x.LuongCoBan),
                SoChoDuyet      = items.Count(x => x.TrangThai == TrangThaiBangLuong.ChoDuyet),
                SoDaDuyet       = items.Count(x => x.TrangThai == TrangThaiBangLuong.DaDuyet),
                SoDaThanhToan   = items.Count(x => x.TrangThai == TrangThaiBangLuong.DaThanhToan),

                DaCoThang = items.Any(),
            };

            return View(vm);
        }

        // ── GENERATE HÀNG LOẠT ───────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generate(int thang, int nam)
        {
            // Kiểm tra đã tạo chưa
            var daCoRoi = await _db.BangLuongs
                .AnyAsync(x => x.Thang == thang && x.Nam == nam);

            if (daCoRoi)
            {
                TempData["Warning"] = $"Bảng lương tháng {thang}/{nam} đã được tạo trước đó.";
                return RedirectToAction(nameof(Index), new { thang, nam });
            }

            // Lấy tất cả NV đang làm
            var nhanViens = await _db.NhanViens
                .Where(x => x.TrangThai)
                .ToListAsync();

            if (!nhanViens.Any())
            {
                TempData["Error"] = "Không có nhân viên nào đang làm việc.";
                return RedirectToAction(nameof(Index), new { thang, nam });
            }

            // Lấy chấm công tháng
            var chamCongs = await _db.ChamCongs
                .Where(x => x.Ngay.Month == thang && x.Ngay.Year == nam)
                .ToListAsync();

            var ccDict = chamCongs
                .GroupBy(x => x.NhanVienId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var bangLuongs = new List<BangLuong>();

            foreach (var nv in nhanViens)
            {
                var ccNV     = ccDict.TryGetValue(nv.NhanVienId, out var cc) ? cc : new List<ChamCong>();
                var ngayCong = ccNV.Count(x => x.LoaiNgay == LoaiNgay.NgayLam);
                var ngayPhep = ccNV.Count(x => x.LoaiNgay == LoaiNgay.NgayPhep);

                // Lương thực tế theo ngày công (ngày phép tính 50%)
                var heSo     = NGAY_CHUAN > 0
                    ? ((decimal)ngayCong + (decimal)ngayPhep * 0.5m) / NGAY_CHUAN
                    : 0;
                var luongThucTe = Math.Round(nv.LuongCoBan * Math.Min(heSo, 1), 0);

                // BHXH
                var bhxh = Math.Round(nv.LuongCoBan * BHXH_PCT, 0);

                // Thuế TNCN
                var thuNhapChiuThue = Math.Max(0, luongThucTe - bhxh - GIAM_TRU_BAN_THAN);
                var thueTNCN        = TinhThueTNCN(thuNhapChiuThue);

                // Thực lĩnh
                var thucLinh = Math.Max(0, luongThucTe - bhxh - thueTNCN);

                bangLuongs.Add(new BangLuong
                {
                    NhanVienId   = nv.NhanVienId,
                    Thang        = thang,
                    Nam          = nam,
                    LuongCoBan   = nv.LuongCoBan,
                    LuongTangCa  = 0,
                    TongPhuCap   = 0,
                    TongKhauTru  = 0,
                    BHXH         = bhxh,
                    ThueTNCN     = thueTNCN,
                    ThucLinh     = thucLinh,
                    TrangThai    = TrangThaiBangLuong.ChoDuyet,
                    NgayTao      = DateTime.Now,
                });
            }

            _db.BangLuongs.AddRange(bangLuongs);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã tạo {bangLuongs.Count} bảng lương tháng {thang}/{nam} thành công!";
            return RedirectToAction(nameof(Index), new { thang, nam });
        }

        // ── CHI TIẾT ─────────────────────────────────────────
        public async Task<IActionResult> Detail(int id)
        {
            var bl = await _db.BangLuongs
                .Include(x => x.NhanVien).ThenInclude(x => x!.PhongBan)
                .FirstOrDefaultAsync(x => x.BangLuongId == id);

            if (bl == null) return NotFound();

            // Lấy chấm công tháng đó
            var chamCong = await _db.ChamCongs
                .Where(x => x.NhanVienId == bl.NhanVienId
                         && x.Ngay.Month == bl.Thang
                         && x.Ngay.Year  == bl.Nam)
                .OrderBy(x => x.Ngay)
                .ToListAsync();

            ViewBag.ChamCong    = chamCong;
            ViewBag.NgayCong    = chamCong.Count(x => x.LoaiNgay == LoaiNgay.NgayLam);
            ViewBag.NgayPhep    = chamCong.Count(x => x.LoaiNgay == LoaiNgay.NgayPhep);
            ViewBag.NgayVang    = chamCong.Count(x => x.LoaiNgay == LoaiNgay.LeTet);
            ViewBag.NgayChuaCC  = NGAY_CHUAN - chamCong.Count;
            ViewBag.NgayChuan   = NGAY_CHUAN;

            return View(bl);
        }

        // ── DUYỆT 1 BẢNG LƯƠNG ───────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duyet(int id)
        {
            var bl = await _db.BangLuongs.Include(x => x.NhanVien).FirstOrDefaultAsync(x => x.BangLuongId == id);
            if (bl == null) return NotFound();

            bl.TrangThai = TrangThaiBangLuong.DaDuyet;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã duyệt bảng lương của {bl.NhanVien?.HoTen}.";
            return RedirectToAction(nameof(Index), new { bl.Thang, bl.Nam });
        }

        // ── DUYỆT TẤT CẢ ─────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DuyetTatCa(int thang, int nam)
        {
            var list = await _db.BangLuongs
                .Where(x => x.Thang == thang && x.Nam == nam
                         && x.TrangThai == TrangThaiBangLuong.ChoDuyet)
                .ToListAsync();

            list.ForEach(x => x.TrangThai = TrangThaiBangLuong.DaDuyet);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã duyệt {list.Count} bảng lương tháng {thang}/{nam}.";
            return RedirectToAction(nameof(Index), new { thang, nam });
        }

        // ── HUỶ DUYỆT ────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDuyet(int id)
        {
            var bl = await _db.BangLuongs.Include(x => x.NhanVien).FirstOrDefaultAsync(x => x.BangLuongId == id);
            if (bl == null) return NotFound();
            if (bl.TrangThai == TrangThaiBangLuong.DaThanhToan)
            {
                TempData["Error"] = "Không thể huỷ duyệt bảng lương đã thanh toán.";
                return RedirectToAction(nameof(Index), new { bl.Thang, bl.Nam });
            }

            bl.TrangThai = TrangThaiBangLuong.ChoDuyet;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã huỷ duyệt bảng lương của {bl.NhanVien?.HoTen}.";
            return RedirectToAction(nameof(Index), new { bl.Thang, bl.Nam });
        }

        // ── THANH TOÁN TẤT CẢ ────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThanhToanTatCa(int thang, int nam)
        {
            var list = await _db.BangLuongs
                .Where(x => x.Thang == thang && x.Nam == nam
                         && x.TrangThai == TrangThaiBangLuong.DaDuyet)
                .ToListAsync();

            if (!list.Any())
            {
                TempData["Warning"] = "Không có bảng lương nào đã duyệt để thanh toán.";
                return RedirectToAction(nameof(Index), new { thang, nam });
            }

            list.ForEach(x => x.TrangThai = TrangThaiBangLuong.DaThanhToan);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã thanh toán {list.Count} bảng lương tháng {thang}/{nam}.";
            return RedirectToAction(nameof(Index), new { thang, nam });
        }

        // ── XOÁ BẢNG LƯƠNG THÁNG ─────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> XoaThang(int thang, int nam)
        {
            var list = await _db.BangLuongs
                .Where(x => x.Thang == thang
                        && x.Nam == nam
                        && x.TrangThai != TrangThaiBangLuong.DaThanhToan)
                .ToListAsync();

            _db.BangLuongs.RemoveRange(list);

            await _db.SaveChangesAsync();

            // Tạo lại luôn
            return await Generate(thang, nam);
        }

        // ── HELPER: Thuế TNCN lũy tiến ───────────────────────
        private static decimal TinhThueTNCN(decimal thuNhapChiuThue)
        {
            if (thuNhapChiuThue <= 0) return 0;

            var bieu = new[]
            {
                (Den: 5_000_000m,       Thue: 0.05m),
                (Den: 10_000_000m,      Thue: 0.10m),
                (Den: 18_000_000m,      Thue: 0.15m),
                (Den: 32_000_000m,      Thue: 0.20m),
                (Den: 52_000_000m,      Thue: 0.25m),
                (Den: 80_000_000m,      Thue: 0.30m),
                (Den: decimal.MaxValue, Thue: 0.35m),
            };

            decimal thue = 0, con = thuNhapChiuThue, prev = 0;

            foreach (var bac in bieu)
            {
                var taxable = bac.Den == decimal.MaxValue
                    ? con
                    : Math.Min(con, bac.Den - prev);
                if (taxable <= 0) break;
                thue += taxable * bac.Thue;
                con  -= taxable;
                prev  = bac.Den;
                if (con <= 0) break;
            }

            return Math.Round(thue, 0);
        }

        // ── API: Thông báo bảng lương chờ duyệt (cho navbar) ──
        [HttpGet]
        public async Task<IActionResult> ThongBao()
        {
            var data = await _db.BangLuongs
                .Where(x =>
                    x.TrangThai == TrangThaiBangLuong.ChoDuyet ||
                    x.TrangThai == TrangThaiBangLuong.DaDuyet
                )
                .GroupBy(x => new { x.Thang, x.Nam })
                .Select(g => new
                {
                    thang = g.Key.Thang,
                    nam = g.Key.Nam,

                    choDuyet = g.Count(x => x.TrangThai == TrangThaiBangLuong.ChoDuyet),
                    choThanhToan = g.Count(x => x.TrangThai == TrangThaiBangLuong.DaDuyet)
                })
                .OrderByDescending(x => x.nam)
                .ThenByDescending(x => x.thang)
                .Take(5)
                .ToListAsync();

            return Json(new
            {
                total = data.Sum(x => x.choDuyet + x.choThanhToan),
                items = data
            });
        }
    }
}