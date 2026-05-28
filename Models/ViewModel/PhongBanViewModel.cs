using System.ComponentModel.DataAnnotations;
using SalaryManagementApp.Models;

namespace SalaryManagementApp.Models.ViewModels
{
    // ── DANH SÁCH ────────────────────────────────────────────
    public class PhongBanIndexViewModel
    {
        public List<PhongBan> PhongBans     { get; set; } = new();
        public string?        Search        { get; set; }

        // Thống kê nhanh
        public int    TongPhongBan  { get; set; }
        public int    TongNhanVien  { get; set; }
        public string PhongDongNhat { get; set; } = "--";
        public string PhongMoiNhat  { get; set; } = "--";
    }

    // ── FORM THÊM / SỬA ──────────────────────────────────────
    public class PhongBanFormViewModel
    {
        public int PhongBanId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên phòng ban.")]
        [StringLength(100, ErrorMessage = "Tên phòng ban tối đa 100 ký tự.")]
        [Display(Name = "Tên phòng ban")]
        public string TenPhongBan { get; set; } = "";

        [StringLength(200, ErrorMessage = "Mô tả tối đa 200 ký tự.")]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày thành lập.")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày thành lập")]
        public DateTime NgayThanhLap { get; set; } = DateTime.Today;

        public bool IsEdit => PhongBanId > 0;
    }
}