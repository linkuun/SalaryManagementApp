using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalaryManagementApp.Models
{
    public enum LoaiNgay { NgayLam, NgayPhep, NgayNghi, LeTet }

    public class ChamCong
    {
        public int ChamCongId { get; set; }

        [Display(Name = "Ngày")]
        public DateTime Ngay { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "Số Giờ Làm")]
        public decimal SoGioLam { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "Giờ Tăng Ca")]
        public decimal GioTangCa { get; set; } = 0;

        [Display(Name = "Loại Ngày")]
        public LoaiNgay LoaiNgay { get; set; } = LoaiNgay.NgayLam;

        [StringLength(200)]
        [Display(Name = "Ghi Chú")]
        public string? GhiChu { get; set; }

        public int NhanVienId { get; set; }
        public NhanVien? NhanVien { get; set; }
    }
}