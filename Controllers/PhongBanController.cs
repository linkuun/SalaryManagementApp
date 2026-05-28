using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;
using SalaryManagementApp.Models;
using SalaryManagementApp.Models.ViewModels;

namespace SalaryManagementApp.Controllers
{
    public class PhongBanController : Controller
    {
        private readonly SalaryDbContext _db;

        public PhongBanController(SalaryDbContext db)
        {
            _db = db;
        }

        // ── DANH SÁCH ────────────────────────────────────────
        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.PhongBans
                .Include(x => x.NhanViens)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(x =>
                    x.TenPhongBan.Contains(search) ||
                    (x.MoTa != null && x.MoTa.Contains(search)));

            var items = await query
                .OrderBy(x => x.TenPhongBan)
                .ToListAsync();

            var vm = new PhongBanIndexViewModel
            {
                PhongBans    = items,
                Search       = search,
                TongPhongBan = await _db.PhongBans.CountAsync(),
                TongNhanVien = await _db.NhanViens.CountAsync(),
                PhongDongNhat = await _db.PhongBans
                    .Include(x => x.NhanViens)
                    .OrderByDescending(x => x.NhanViens.Count)
                    .Select(x => x.TenPhongBan)
                    .FirstOrDefaultAsync() ?? "--",
                PhongMoiNhat = await _db.PhongBans
                    .OrderByDescending(x => x.NgayThanhLap)
                    .Select(x => x.TenPhongBan)
                    .FirstOrDefaultAsync() ?? "--",
            };

            return View(vm);
        }

        // ── THÊM MỚI ─────────────────────────────────────────
        public IActionResult Create()
        {
            return View(new PhongBanFormViewModel
            {
                NgayThanhLap = DateTime.Today,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PhongBanFormViewModel vm)
        {
            if (await _db.PhongBans.AnyAsync(x => x.TenPhongBan == vm.TenPhongBan.Trim()))
                ModelState.AddModelError("TenPhongBan", "Tên phòng ban đã tồn tại.");

            if (!ModelState.IsValid)
                return View(vm);

            var pb = new PhongBan
            {
                TenPhongBan  = vm.TenPhongBan.Trim(),
                MoTa         = vm.MoTa?.Trim(),
                NgayThanhLap = vm.NgayThanhLap,
            };

            _db.PhongBans.Add(pb);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã thêm phòng ban <strong>{pb.TenPhongBan}</strong> thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ── CHỈNH SỬA ────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var pb = await _db.PhongBans.FindAsync(id);
            if (pb == null) return NotFound();

            return View(new PhongBanFormViewModel
            {
                PhongBanId   = pb.PhongBanId,
                TenPhongBan  = pb.TenPhongBan,
                MoTa         = pb.MoTa,
                NgayThanhLap = pb.NgayThanhLap,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PhongBanFormViewModel vm)
        {
            if (id != vm.PhongBanId) return BadRequest();

            if (await _db.PhongBans.AnyAsync(x =>
                x.TenPhongBan == vm.TenPhongBan.Trim() &&
                x.PhongBanId  != id))
                ModelState.AddModelError("TenPhongBan", "Tên phòng ban đã tồn tại.");

            if (!ModelState.IsValid)
                return View(vm);

            var pb = await _db.PhongBans.FindAsync(id);
            if (pb == null) return NotFound();

            pb.TenPhongBan  = vm.TenPhongBan.Trim();
            pb.MoTa         = vm.MoTa?.Trim();
            pb.NgayThanhLap = vm.NgayThanhLap;

            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật phòng ban <strong>{pb.TenPhongBan}</strong> thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ── XOÁ ──────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var pb = await _db.PhongBans
                .Include(x => x.NhanViens)
                .FirstOrDefaultAsync(x => x.PhongBanId == id);

            if (pb == null) return NotFound();

            if (pb.NhanViens.Any())
            {
                TempData["Error"] = $"Không thể xoá <strong>{pb.TenPhongBan}</strong> vì còn <strong>{pb.NhanViens.Count} nhân viên</strong> đang thuộc phòng này.";
                return RedirectToAction(nameof(Index));
            }

            _db.PhongBans.Remove(pb);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã xoá phòng ban <strong>{pb.TenPhongBan}</strong> thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}