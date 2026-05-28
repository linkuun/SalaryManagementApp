using System.ComponentModel.DataAnnotations;
using SalaryManagementApp.Models;

namespace SalaryManagementApp.Models.ViewModels
{
    // ── DANH SÁCH ─────────────────────────────────────────────
    public class PhuCapIndexViewModel
    {
        public List<PhuCap> DanhMuc     { get; set; } = new();
        public string?      LoaiFilter  { get; set; }

        public decimal TongPhuCap  { get; set; }
        public decimal TongKhauTru { get; set; }
        public int     SoPhuCap    { get; set; }
        public int     SoKhauTru   { get; set; }
    }

    // ── FORM ──────────────────────────────────────────────────
    public class PhuCapFormViewModel
    {
        public int PhuCapId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên.")]
        [StringLength(100)]
        [Display(Name = "Tên phụ cấp / khấu trừ")]
        public string TenPhuCap { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số tiền.")]
        [Range(0, 999_000_000, ErrorMessage = "Số tiền không hợp lệ.")]
        [Display(Name = "Số tiền (₫)")]
        public decimal SoTien { get; set; }

        [Display(Name = "Loại")]
        public LoaiPhuCap Loai { get; set; } = LoaiPhuCap.PhuCap;

        [StringLength(200)]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        public bool IsEdit => PhuCapId > 0;
    }
}