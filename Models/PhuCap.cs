using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalaryManagementApp.Models
{
    public enum LoaiPhuCap { PhuCap, KhauTru }

    public class PhuCap
    {
        public int PhuCapId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Tên Phụ Cấp")]
        public string TenPhuCap { get; set; } = "";

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Số Tiền")]
        public decimal SoTien { get; set; }

        [Display(Name = "Loại")]
        public LoaiPhuCap Loai { get; set; } = LoaiPhuCap.PhuCap;

        [StringLength(200)]
        [Display(Name = "Mô Tả")]
        public string? MoTa { get; set; }

        public int BangLuongId { get; set; }
        public BangLuong? BangLuong { get; set; }
    }
}