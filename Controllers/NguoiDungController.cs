using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;
using SalaryManagementApp.Models;

namespace SalaryManagementApp.Controllers
{
    public class NguoiDungController : Controller
    {
        private readonly SalaryDbContext _context;
        private readonly IWebHostEnvironment _env;

        public NguoiDungController(SalaryDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env     = env;
        }

        // ── Helper: lấy user đang đăng nhập ─────────────────
        private NguoiDung? GetCurrentUser()
        {
            var tenDangNhap = HttpContext.Session.GetString("AdminUser");
            if (string.IsNullOrEmpty(tenDangNhap)) return null;
            return _context.NguoiDungs.FirstOrDefault(n => n.TenDangNhap == tenDangNhap);
        }

        // ════════════════════════════════════════════════════
        // ĐĂNG KÝ
        // ════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult DangKy()
        {
            if (HttpContext.Session.GetString("AdminUser") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangKy(NguoiDung nguoiDung)
        {
            if (!ModelState.IsValid) return View(nguoiDung);

            var trung = _context.NguoiDungs
                .Any(n => n.TenDangNhap == nguoiDung.TenDangNhap);
            if (trung)
            {
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập này đã có người sử dụng!");
                return View(nguoiDung);
            }

            nguoiDung.VaiTro  = "Admin";
            nguoiDung.NgayTao = DateTime.Now;

            _context.NguoiDungs.Add(nguoiDung);
            _context.SaveChanges();

            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("DangNhap");
        }

        // ════════════════════════════════════════════════════
        // ĐĂNG NHẬP
        // ════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult DangNhap()
        {
            if (HttpContext.Session.GetString("AdminUser") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangNhap(string tenDangNhap, string matKhau, bool ghiNho = false)
        {
            var nguoiDung = _context.NguoiDungs
                .FirstOrDefault(n => n.TenDangNhap == tenDangNhap && n.MatKhau == matKhau);

            if (nguoiDung == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng!");
                return View();
            }

            HttpContext.Session.SetString("AdminUser", nguoiDung.TenDangNhap);
            HttpContext.Session.SetString("AdminHoTen", nguoiDung.HoTen);
            HttpContext.Session.SetInt32("AdminId", nguoiDung.Id);

            return RedirectToAction("Index", "Home");
        }

        // ════════════════════════════════════════════════════
        // ĐĂNG XUẤT
        // ════════════════════════════════════════════════════
        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("DangNhap");
        }

        // ════════════════════════════════════════════════════
        // HỒ SƠ CÁ NHÂN
        // ════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult HoSo()
        {
            var user = GetCurrentUser();
            if (user == null) return RedirectToAction("DangNhap");
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HoSo(NguoiDung model, string? croppedData)
        {
            var user = GetCurrentUser();
            if (user == null) return RedirectToAction("DangNhap");

            ModelState.Remove("MatKhau");
            ModelState.Remove("TenDangNhap");
            ModelState.Remove("AnhDaiDien");

            if (!ModelState.IsValid) return View(model);

            // Lưu ảnh từ base64 (crop canvas)
            if (!string.IsNullOrEmpty(croppedData) && croppedData.StartsWith("data:image"))
            {
                try
                {
                    var folder = Path.Combine(_env.WebRootPath, "images", "avatars");
                    Directory.CreateDirectory(folder);

                    // Xoá ảnh cũ
                    if (!string.IsNullOrEmpty(user.AnhDaiDien))
                    {
                        var old = Path.Combine(folder, user.AnhDaiDien);
                        if (System.IO.File.Exists(old)) System.IO.File.Delete(old);
                    }

                    // Decode base64
                    var base64 = croppedData.Substring(croppedData.IndexOf(',') + 1);
                    var bytes  = Convert.FromBase64String(base64);
                    var fileName = $"avatar_{user.Id}_{DateTime.Now.Ticks}.jpg";

                    await System.IO.File.WriteAllBytesAsync(Path.Combine(folder, fileName), bytes);
                    user.AnhDaiDien = fileName;

                    // Cập nhật session avatar
                    HttpContext.Session.SetString("AdminAnh", fileName);
                }
                catch
                {
                    // Bỏ qua lỗi upload ảnh, vẫn lưu thông tin khác
                }
            }

            user.HoTen       = model.HoTen.Trim();
            user.Email       = model.Email.Trim();
            user.SoDienThoai = model.SoDienThoai?.Trim();

            _context.SaveChanges();

            HttpContext.Session.SetString("AdminHoTen", user.HoTen);

            TempData["Success"] = "Đã cập nhật hồ sơ thành công!";
            return RedirectToAction("HoSo");
        }

        // ════════════════════════════════════════════════════
        // ĐỔI MẬT KHẨU
        // ════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult DoiMatKhau()
        {
            if (GetCurrentUser() == null) return RedirectToAction("DangNhap");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhan)
        {
            var user = GetCurrentUser();
            if (user == null) return RedirectToAction("DangNhap");

            if (user.MatKhau != matKhauCu)
            {
                ModelState.AddModelError("matKhauCu", "Mật khẩu hiện tại không đúng!");
                return View();
            }

            if (matKhauMoi != xacNhan)
            {
                ModelState.AddModelError("xacNhan", "Mật khẩu xác nhận không khớp!");
                return View();
            }

            if (matKhauMoi.Length < 6)
            {
                ModelState.AddModelError("matKhauMoi", "Mật khẩu mới tối thiểu 6 ký tự!");
                return View();
            }

            user.MatKhau = matKhauMoi;
            _context.SaveChanges();

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("HoSo");
        }

        // ── UPLOAD ẢNH AJAX ───────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadAnh([FromBody] UploadAnhRequest req)
        {
            var user = GetCurrentUser();
            if (user == null) return Json(new { success = false, message = "Chưa đăng nhập" });

            if (string.IsNullOrEmpty(req.ImageData) || !req.ImageData.StartsWith("data:image"))
                return Json(new { success = false, message = "Dữ liệu ảnh không hợp lệ" });

            try
            {
                var folder   = Path.Combine(_env.WebRootPath, "images", "avatars");
                Directory.CreateDirectory(folder);

                if (!string.IsNullOrEmpty(user.AnhDaiDien))
                {
                    var old = Path.Combine(folder, user.AnhDaiDien);
                    if (System.IO.File.Exists(old)) System.IO.File.Delete(old);
                }

                var base64   = req.ImageData.Substring(req.ImageData.IndexOf(',') + 1);
                var bytes    = Convert.FromBase64String(base64);
                var fileName = $"avatar_{user.Id}_{DateTime.Now.Ticks}.jpg";

                await System.IO.File.WriteAllBytesAsync(Path.Combine(folder, fileName), bytes);

                user.AnhDaiDien = fileName;
                _context.SaveChanges();

                HttpContext.Session.SetString("AdminAnh", fileName);

                return Json(new { success = true, fileName });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class UploadAnhRequest
        {
            public string ImageData { get; set; } = "";
        }
    }
}