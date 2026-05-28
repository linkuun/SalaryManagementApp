using System.ComponentModel.DataAnnotations;
using SalaryManagementApp.Models;

namespace SalaryManagementApp.Models.ViewModels
{
    // ── DANH SÁCH ────────────────────────────────────────────
    public class NhanVienIndexViewModel
    {
        public List<NhanVien> NhanViens    { get; set; } = new();
        public List<PhongBan> PhongBans    { get; set; } = new();

        // Bộ lọc
        public string? Search      { get; set; }
        public int?    PhongBanId  { get; set; }
        public string? TrangThai   { get; set; }

        // Phân trang
        public int CurrentPage  { get; set; } = 1;
        public int TotalPages   { get; set; }
        public int TotalRecords { get; set; }

        public bool HasPrev => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;

        // Thống kê nhanh
        public int TongNhanVien { get; set; }
        public int DangLamViec  { get; set; }
        public int NghiViec     { get; set; }
        public int MoiThangNay  { get; set; }
    }

    // ── FORM THÊM / SỬA ──────────────────────────────────────
    public class NhanVienFormViewModel
    {
        public int NhanVienId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập mã nhân viên.")]
        [StringLength(20, ErrorMessage = "Mã nhân viên tối đa 20 ký tự.")]
        [Display(Name = "Mã nhân viên")]
        public string MaNhanVien { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [StringLength(150)]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [StringLength(15)]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Giới tính")]
        public bool GioiTinh { get; set; } = true;

        [StringLength(200)]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập chức vụ.")]
        [StringLength(100)]
        [Display(Name = "Chức vụ")]
        public string ChucVu { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng chọn phòng ban.")]
        [Display(Name = "Phòng ban")]
        public int PhongBanId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lương cơ bản.")]
        [Range(0, 999_000_000, ErrorMessage = "Lương cơ bản không hợp lệ.")]
        [Display(Name = "Lương cơ bản (₫)")]
        public decimal LuongCoBan { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày vào làm.")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày vào làm")]
        public DateTime NgayVaoLam { get; set; } = DateTime.Today;

        [Display(Name = "Trạng thái")]
        public bool TrangThai { get; set; } = true;

        public bool IsEdit => NhanVienId > 0;
    }
}