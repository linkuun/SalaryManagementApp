using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;
using SalaryManagementApp.Models;
using SalaryManagementApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace SalaryManagementApp.Controllers
{

    public class ChamCongController : Controller
    {
        private readonly SalaryDbContext _db;
        private const int NGAY_CHUAN = 26;

        public ChamCongController(SalaryDbContext db)
        {
            _db = db;
        }

        // ── BẢNG CHẤM CÔNG THEO THÁNG ────────────────────────
        public async Task<IActionResult> Index(int? thang, int? nam, int? phongBanId)
        {
            var now   = DateTime.Now;
            thang   ??= now.Month;
            nam     ??= now.Year;

            var soNgayTrongThang = DateTime.DaysInMonth(nam.Value, thang.Value);

            // Lấy tất cả NV đang làm việc
            var nvQuery = _db.NhanViens
                .Include(x => x.PhongBan)
                .Where(x => x.TrangThai)
                .AsQueryable();

            if (phongBanId.HasValue)
                nvQuery = nvQuery.Where(x => x.PhongBanId == phongBanId);

            var nhanViens = await nvQuery
                .OrderBy(x => x.PhongBan!.TenPhongBan)
                .ThenBy(x => x.HoTen)
                .ToListAsync();

            // Lấy toàn bộ chấm công của tháng
            var chamCongs = await _db.ChamCongs
                .Where(x => x.Ngay.Month == thang && x.Ngay.Year == nam)
                .ToListAsync();

            // Map thành dict để tra nhanh
            var ccDict = chamCongs
                .GroupBy(x => x.NhanVienId)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToDictionary(x => x.Ngay.Day, x => x.LoaiNgay)
                );

            // Tạo danh sách hàng cho bảng
            var rows = nhanViens.Select(nv =>
            {
                var ccNV = ccDict.TryGetValue(nv.NhanVienId, out var d) ? d : new Dictionary<int, LoaiNgay>();
                return new ChamCongRowItem
                {
                    NhanVienId  = nv.NhanVienId,
                    HoTen       = nv.HoTen,
                    MaNV        = nv.MaNhanVien,
                    PhongBan    = nv.PhongBan?.TenPhongBan ?? "--",
                    NgayCong    = ccNV.Values.Count(x => x == LoaiNgay.NgayLam),
                    NgayPhep    = ccNV.Values.Count(x => x == LoaiNgay.NgayPhep),
                    NgayKhongLuong = ccNV.Values.Count(x => x == LoaiNgay.NgayNghi),
                    NgayVang    = ccNV.Values.Count(x => x == LoaiNgay.LeTet),
                    ChamCongTheoNgay = ccNV,
                };
            }).ToList();

            var vm = new ChamCongIndexViewModel
            {
                Thang           = thang.Value,
                Nam             = nam.Value,
                PhongBanId      = phongBanId,
                SoNgayTrongThang = soNgayTrongThang,
                NgayChuanThang  = NGAY_CHUAN,
                Rows            = rows,
                PhongBans       = await _db.PhongBans.OrderBy(x => x.TenPhongBan).ToListAsync(),

                // Thống kê tổng
                TongNVChuaCC    = nhanViens.Count - rows.Count(x => x.NgayCong > 0),
                TBNgayCong = rows.Any()
                    ? Math.Round((decimal)rows.Average(x => x.NgayCong), 1)
                    : 0,
                TongNgayPhep    = rows.Sum(x => x.NgayPhep),
                TongVang        = rows.Sum(x => x.NgayVang),
            };

            return View(vm);
        }

        // ── LƯU CHẤM CÔNG (POST từ bảng) ─────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Luu(ChamCongLuuRequest req)
        {
            if (req.Thang < 1 || req.Thang > 12 || req.Nam < 2000)
                return BadRequest("Tháng/năm không hợp lệ.");

            // Xoá toàn bộ CC cũ của NV trong tháng đó
            var ccCu = await _db.ChamCongs
                .Where(x => x.NhanVienId == req.NhanVienId
                         && x.Ngay.Month == req.Thang
                         && x.Ngay.Year  == req.Nam)
                .ToListAsync();

            _db.ChamCongs.RemoveRange(ccCu);

            // Thêm lại theo dữ liệu mới
            var soNgay = DateTime.DaysInMonth(req.Nam, req.Thang);
            var newCC  = new List<ChamCong>();

            for (int ngay = 1; ngay <= soNgay; ngay++)
            {
                var date = new DateTime(req.Nam, req.Thang, ngay);

                // Bỏ qua Chủ Nhật
                if (date.DayOfWeek == DayOfWeek.Sunday) continue;

                // Lấy trạng thái từ request
                var key = $"cc_{req.NhanVienId}_{ngay}";
                if (req.ChamCong != null && req.ChamCong.TryGetValue(key, out var trangThai))
                {
                    if (Enum.TryParse<LoaiNgay>(trangThai, out var loai))
                    {
                        newCC.Add(new ChamCong
                        {
                            NhanVienId = req.NhanVienId,
                            Ngay       = date,
                            SoGioLam   = loai == LoaiNgay.NgayLam ? 8 : 0,
                            GioTangCa  = 0,
                            LoaiNgay   = loai,
                        });
                    }
                }
            }

            _db.ChamCongs.AddRange(newCC);
            await _db.SaveChangesAsync();

            return Json(new
            {
                success  = true,
                ngayCong = newCC.Count(x => x.LoaiNgay == LoaiNgay.NgayLam),
                ngayPhep = newCC.Count(x => x.LoaiNgay == LoaiNgay.NgayPhep),
            });
        }

        // ── LƯU NHANH 1 Ô (AJAX) ─────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LuuNhanh(int nhanVienId, int ngay, int thang, int nam, string loai)
        {
            var date = new DateTime(nam, thang, ngay);

            var existing = await _db.ChamCongs
                .FirstOrDefaultAsync(x => x.NhanVienId == nhanVienId && x.Ngay == date);

            if (string.IsNullOrEmpty(loai) || loai == "none")
            {
                if (existing != null)
                {
                    _db.ChamCongs.Remove(existing);
                    await _db.SaveChangesAsync();
                }
                return Json(new { success = true });
            }

            if (!Enum.TryParse<LoaiNgay>(loai, out var loaiNgay))
                return BadRequest("Loại ngày không hợp lệ.");

            if (existing != null)
            {
                existing.LoaiNgay = loaiNgay;
                existing.SoGioLam = loaiNgay == LoaiNgay.NgayLam ? 8 : 0;
            }
            else
            {
                _db.ChamCongs.Add(new ChamCong
                {
                    NhanVienId = nhanVienId,
                    Ngay       = date,
                    SoGioLam   = loaiNgay == LoaiNgay.NgayLam ? 8 : 0,
                    GioTangCa  = 0,
                    LoaiNgay   = loaiNgay,
                });
            }

            await _db.SaveChangesAsync();
            return Json(new { success = true, loai = loaiNgay.ToString() });
        }

        // ── TỔNG HỢP THÁNG (JSON cho Dashboard sau) ──────────
        public async Task<IActionResult> TongHop(int thang, int nam)
        {
            var data = await _db.NhanViens
                .Where(x => x.TrangThai)
                .Select(x => new
                {
                    x.NhanVienId,
                    x.HoTen,
                    NgayCong = x.ChamCongs
                        .Count(c => c.Ngay.Month == thang
                                 && c.Ngay.Year  == nam
                                 && c.LoaiNgay   == LoaiNgay.NgayLam),
                })
                .ToListAsync();

            var tbNgayCong = data.Any() ? data.Average(x => x.NgayCong) : 0;
            return Json(new { tbNgayCong = Math.Round(tbNgayCong, 1), total = data.Count });
        }
    }
}