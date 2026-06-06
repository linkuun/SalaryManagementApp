using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;
using SalaryManagementApp.Models;
using SalaryManagementApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace SalaryManagementApp.Controllers
{

    public class NhanVienController : Controller
    {
        private readonly SalaryDbContext _db;

        public NhanVienController(SalaryDbContext db)
        {
            _db = db;
        }

        // ── DANH SÁCH ────────────────────────────────────────
        public async Task<IActionResult> Index(string? search, int? phongBanId, string? trangThai, int page = 1)
        {
            const int pageSize = 10;

            var query = _db.NhanViens
                .Include(x => x.PhongBan)
                .AsQueryable();

            // Tìm kiếm
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(x =>
                    x.HoTen.Contains(search) ||
                    x.MaNhanVien.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.SoDienThoai!.Contains(search));

            // Lọc phòng ban
            if (phongBanId.HasValue)
                query = query.Where(x => x.PhongBanId == phongBanId);

            // Lọc trạng thái
            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                bool active = trangThai == "active";
                query = query.Where(x => x.TrangThai == active);
            }

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.NgayVaoLam)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new NhanVienIndexViewModel
            {
                NhanViens    = items,
                Search       = search,
                PhongBanId   = phongBanId,
                TrangThai    = trangThai,
                CurrentPage  = page,
                TotalPages   = (int)Math.Ceiling(total / (double)pageSize),
                TotalRecords = total,
                PhongBans    = await _db.PhongBans.OrderBy(x => x.TenPhongBan).ToListAsync(),

                // Thống kê nhanh trên đầu trang
                TongNhanVien    = await _db.NhanViens.CountAsync(),
                DangLamViec     = await _db.NhanViens.CountAsync(x => x.TrangThai),
                NghiViec        = await _db.NhanViens.CountAsync(x => !x.TrangThai),
                MoiThangNay     = await _db.NhanViens.CountAsync(x =>
                    x.NgayVaoLam.Month == DateTime.Now.Month &&
                    x.NgayVaoLam.Year  == DateTime.Now.Year),
            };

            return View(vm);
        }

        // ── THÊM MỚI ─────────────────────────────────────────
        public async Task<IActionResult> Create()
        {
            await LoadPhongBanSelectList();
            return View(new NhanVienFormViewModel
            {
                NgayVaoLam = DateTime.Today,
                GioiTinh   = true,
                TrangThai  = true,
                MaNhanVien = await GenerateMaNhanVien(),
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhanVienFormViewModel vm)
        {
            // Kiểm tra mã NV trùng
            if (await _db.NhanViens.AnyAsync(x => x.MaNhanVien == vm.MaNhanVien))
                ModelState.AddModelError("MaNhanVien", "Mã nhân viên đã tồn tại.");

            // Kiểm tra email trùng
            if (await _db.NhanViens.AnyAsync(x => x.Email == vm.Email))
                ModelState.AddModelError("Email", "Email đã được sử dụng.");

            if (!ModelState.IsValid)
            {
                await LoadPhongBanSelectList(vm.PhongBanId);
                return View(vm);
            }

            var nv = new NhanVien
            {
                HoTen        = vm.HoTen.Trim(),
                MaNhanVien   = vm.MaNhanVien.Trim().ToUpper(),
                Email        = vm.Email.Trim().ToLower(),
                SoDienThoai  = vm.SoDienThoai?.Trim(),
                NgaySinh     = vm.NgaySinh,
                GioiTinh     = vm.GioiTinh,
                DiaChi       = vm.DiaChi?.Trim(),
                ChucVu       = vm.ChucVu.Trim(),
                LuongCoBan   = vm.LuongCoBan,
                NgayVaoLam   = vm.NgayVaoLam,
                TrangThai    = vm.TrangThai,
                PhongBanId   = vm.PhongBanId,
            };

            _db.NhanViens.Add(nv);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã thêm nhân viên {nv.HoTen} ({nv.MaNhanVien}) thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ── CHỈNH SỬA ────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var nv = await _db.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();

            await LoadPhongBanSelectList(nv.PhongBanId);
            return View(new NhanVienFormViewModel
            {
                NhanVienId   = nv.NhanVienId,
                HoTen        = nv.HoTen,
                MaNhanVien   = nv.MaNhanVien,
                Email        = nv.Email,
                SoDienThoai  = nv.SoDienThoai,
                NgaySinh     = nv.NgaySinh,
                GioiTinh     = nv.GioiTinh,
                DiaChi       = nv.DiaChi,
                ChucVu       = nv.ChucVu,
                LuongCoBan   = nv.LuongCoBan,
                NgayVaoLam   = nv.NgayVaoLam,
                TrangThai    = nv.TrangThai,
                PhongBanId   = nv.PhongBanId,
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NhanVienFormViewModel vm)
        {
            if (id != vm.NhanVienId) return BadRequest();

            if (await _db.NhanViens.AnyAsync(x => x.MaNhanVien == vm.MaNhanVien && x.NhanVienId != id))
                ModelState.AddModelError("MaNhanVien", "Mã nhân viên đã tồn tại.");

            if (await _db.NhanViens.AnyAsync(x => x.Email == vm.Email && x.NhanVienId != id))
                ModelState.AddModelError("Email", "Email đã được sử dụng.");

            if (!ModelState.IsValid)
            {
                await LoadPhongBanSelectList(vm.PhongBanId);
                return View(vm);
            }

            var nv = await _db.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();

            nv.HoTen       = vm.HoTen.Trim();
            nv.MaNhanVien  = vm.MaNhanVien.Trim().ToUpper();
            nv.Email       = vm.Email.Trim().ToLower();
            nv.SoDienThoai = vm.SoDienThoai?.Trim();
            nv.NgaySinh    = vm.NgaySinh;
            nv.GioiTinh    = vm.GioiTinh;
            nv.DiaChi      = vm.DiaChi?.Trim();
            nv.ChucVu      = vm.ChucVu.Trim();
            nv.LuongCoBan  = vm.LuongCoBan;
            nv.NgayVaoLam  = vm.NgayVaoLam;
            nv.TrangThai   = vm.TrangThai;
            nv.PhongBanId  = vm.PhongBanId;

            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật thông tin {nv.HoTen} thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ── XOÁ ──────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var nv = await _db.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();

            // Kiểm tra có bảng lương chưa
            var coBangLuong = await _db.BangLuongs.AnyAsync(x => x.NhanVienId == id);
            if (coBangLuong)
            {
                TempData["Error"] = $"Không thể xoá {nv.HoTen} vì đã có dữ liệu bảng lương liên quan.";
                return RedirectToAction(nameof(Index));
            }

            _db.NhanViens.Remove(nv);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã xoá nhân viên {nv.HoTen} thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ── HELPERS ──────────────────────────────────────────
        private async Task LoadPhongBanSelectList(int? selectedId = null)
        {
            var list = await _db.PhongBans.OrderBy(x => x.TenPhongBan).ToListAsync();
            ViewBag.PhongBans = new SelectList(list, "PhongBanId", "TenPhongBan", selectedId);
        }

        private async Task<string> GenerateMaNhanVien()
        {
            var last = await _db.NhanViens
                .OrderByDescending(x => x.NhanVienId)
                .Select(x => x.MaNhanVien)
                .FirstOrDefaultAsync();

            if (last == null) return "NV0001";

            if (int.TryParse(last.Replace("NV", ""), out int num))
                return $"NV{(num + 1):D4}";

            return $"NV{(await _db.NhanViens.CountAsync() + 1):D4}";
        }

        // ── API: Tìm kiếm nhanh cho navbar ────────────────────
        [HttpGet]
        public async Task<IActionResult> TimKiem(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Json(new List<object>());

            var grads = new[]
            {
                "linear-gradient(135deg,#6C63FF,#7C3AED)",
                "linear-gradient(135deg,#0D9488,#14B8A6)",
                "linear-gradient(135deg,#D97706,#F59E0B)",
                "linear-gradient(135deg,#E11D48,#F43F5E)",
                "linear-gradient(135deg,#4F46E5,#6C63FF)",
            };

            var list = await _db.NhanViens
                .Include(x => x.PhongBan)
                .Where(x => x.TrangThai && (
                    x.HoTen.Contains(q) ||
                    x.MaNhanVien.Contains(q) ||
                    x.Email.Contains(q) ||
                    (x.SoDienThoai != null && x.SoDienThoai.Contains(q))
                ))
                .OrderBy(x => x.HoTen)
                .Take(6)
                .ToListAsync();

            var data = list.Select((x, i) => new
            {
                id = x.NhanVienId,
                hoTen = x.HoTen,
                maNV = x.MaNhanVien,
                phongBan = x.PhongBan?.TenPhongBan ?? "--",
                initials = string.Join("", x.HoTen.Split(' ')
                    .Where(w => w.Length > 0)
                    .TakeLast(2)
                    .Select(w => w.Substring(0, 1).ToUpper())),
                gradient = grads[i % grads.Length]
            });

            return Json(data);
        }
    }
}