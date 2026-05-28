using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;
using SalaryManagementApp.Models;
using SalaryManagementApp.Models.ViewModels;

namespace SalaryManagementApp.Controllers
{
    public class PhuCapController : Controller
    {
        private readonly SalaryDbContext _db;

        public PhuCapController(SalaryDbContext db)
        {
            _db = db;
        }

        // ── DANH SÁCH ────────────────────────────────────────
        public async Task<IActionResult> Index(string? loai)
        {
            var query = _db.PhuCaps.Include(x => x.BangLuong).AsQueryable();

            if (!string.IsNullOrEmpty(loai) && Enum.TryParse<LoaiPhuCap>(loai, out var l))
                query = query.Where(x => x.Loai == l);

            // Lấy danh mục phụ cấp mẫu (không gắn bảng lương)
            var danhMuc = await _db.PhuCaps
                .Where(x => x.BangLuongId == 0)
                .OrderBy(x => x.Loai)
                .ThenBy(x => x.TenPhuCap)
                .ToListAsync();

            var vm = new PhuCapIndexViewModel
            {
                DanhMuc      = danhMuc,
                LoaiFilter   = loai,
                TongPhuCap   = danhMuc.Where(x => x.Loai == LoaiPhuCap.PhuCap).Sum(x => x.SoTien),
                TongKhauTru  = danhMuc.Where(x => x.Loai == LoaiPhuCap.KhauTru).Sum(x => x.SoTien),
                SoPhuCap     = danhMuc.Count(x => x.Loai == LoaiPhuCap.PhuCap),
                SoKhauTru    = danhMuc.Count(x => x.Loai == LoaiPhuCap.KhauTru),
            };

            return View(vm);
        }

        // ── THÊM MỚI ─────────────────────────────────────────
        public IActionResult Create()
        {
            return View(new PhuCapFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PhuCapFormViewModel vm)
        {
            if (await _db.PhuCaps.AnyAsync(x =>
                x.TenPhuCap == vm.TenPhuCap.Trim() && x.BangLuongId == 0))
                ModelState.AddModelError("TenPhuCap", "Tên phụ cấp/khấu trừ đã tồn tại.");

            if (!ModelState.IsValid)
                return View(vm);

            _db.PhuCaps.Add(new PhuCap
            {
                TenPhuCap  = vm.TenPhuCap.Trim(),
                SoTien     = vm.SoTien,
                Loai       = vm.Loai,
                MoTa       = vm.MoTa?.Trim(),
                BangLuongId = 0, // 0 = danh mục mẫu, chưa gắn bảng lương
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm <strong>{vm.TenPhuCap}</strong> vào danh mục.";
            return RedirectToAction(nameof(Index));
        }

        // ── CHỈNH SỬA ────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var pc = await _db.PhuCaps.FindAsync(id);
            if (pc == null) return NotFound();

            return View(new PhuCapFormViewModel
            {
                PhuCapId  = pc.PhuCapId,
                TenPhuCap = pc.TenPhuCap,
                SoTien    = pc.SoTien,
                Loai      = pc.Loai,
                MoTa      = pc.MoTa,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PhuCapFormViewModel vm)
        {
            if (id != vm.PhuCapId) return BadRequest();

            if (await _db.PhuCaps.AnyAsync(x =>
                x.TenPhuCap == vm.TenPhuCap.Trim() &&
                x.BangLuongId == 0 &&
                x.PhuCapId != id))
                ModelState.AddModelError("TenPhuCap", "Tên đã tồn tại.");

            if (!ModelState.IsValid)
                return View(vm);

            var pc = await _db.PhuCaps.FindAsync(id);
            if (pc == null) return NotFound();

            pc.TenPhuCap = vm.TenPhuCap.Trim();
            pc.SoTien    = vm.SoTien;
            pc.Loai      = vm.Loai;
            pc.MoTa      = vm.MoTa?.Trim();

            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật <strong>{pc.TenPhuCap}</strong>.";
            return RedirectToAction(nameof(Index));
        }

        // ── XOÁ ──────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var pc = await _db.PhuCaps.FindAsync(id);
            if (pc == null) return NotFound();

            _db.PhuCaps.Remove(pc);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã xoá <strong>{pc.TenPhuCap}</strong>.";
            return RedirectToAction(nameof(Index));
        }

        // ── TÍNH THUẾ TNCN (API dùng khi tạo bảng lương) ────
        [HttpGet]
        public IActionResult TinhThue(decimal thuNhapChiuThue)
        {
            var thue = TinhThueTNCN(thuNhapChiuThue);
            return Json(new { thue, thuNhapChiuThue });
        }

        // ── TÍNH BHXH + THUẾ (API) ────────────────────────────
        [HttpGet]
        public IActionResult TinhKhauTru(decimal luongCoBan, decimal tongPhuCap = 0)
        {
            var bhxh        = Math.Round(luongCoBan * 0.08m, 0);
            var thuNhapGop  = luongCoBan + tongPhuCap - bhxh - 11_000_000; // giảm trừ bản thân
            var thue        = TinhThueTNCN(Math.Max(0, thuNhapGop));
            var tongKhauTru = bhxh + thue;
            var thucLinh    = luongCoBan + tongPhuCap - tongKhauTru;

            return Json(new {
                bhxh,
                thue,
                tongKhauTru,
                thucLinh     = Math.Max(0, thucLinh),
                thuNhapChiuThue = Math.Max(0, thuNhapGop),
            });
        }

        // ── HELPER: Thuế TNCN lũy tiến (Biểu thuế 2024) ─────
        public static decimal TinhThueTNCN(decimal thuNhapChiuThue)
        {
            if (thuNhapChiuThue <= 0) return 0;

            // Biểu thuế lũy tiến từng phần (VNĐ/tháng)
            var bieu = new[]
            {
                (Den: 5_000_000m,   Thue: 0.05m),
                (Den: 10_000_000m,  Thue: 0.10m),
                (Den: 18_000_000m,  Thue: 0.15m),
                (Den: 32_000_000m,  Thue: 0.20m),
                (Den: 52_000_000m,  Thue: 0.25m),
                (Den: 80_000_000m,  Thue: 0.30m),
                (Den: decimal.MaxValue, Thue: 0.35m),
            };

            decimal thue = 0;
            decimal con  = thuNhapChiuThue;
            decimal prev = 0;

            foreach (var bac in bieu)
            {
                var bac_den = bac.Den == decimal.MaxValue ? con : Math.Min(con, bac.Den - prev);
                var taxable = Math.Min(con, bac.Den == decimal.MaxValue ? con : bac.Den - prev);
                if (taxable <= 0) break;
                thue += taxable * bac.Thue;
                con  -= taxable;
                prev  = bac.Den;
                if (con <= 0) break;
            }

            return Math.Round(thue, 0);
        }
    }
}