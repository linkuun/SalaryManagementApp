using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalaryManagementApp.Models
{
    public enum TrangThaiBangLuong { ChoDuyet, DaDuyet, DaThanhToan }

    public class BangLuong
    {
        public int BangLuongId { get; set; }

        [Display(Name = "Tháng")]
        public int Thang { get; set; }

        [Display(Name = "Năm")]
        public int Nam { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Lương Cơ Bản")]
        public decimal LuongCoBan { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Lương Tăng Ca")]
        public decimal LuongTangCa { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Tổng Phụ Cấp")]
        public decimal TongPhuCap { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Tổng Khấu Trừ")]
        public decimal TongKhauTru { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "BHXH (8%)")]
        public decimal BHXH { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Thuế TNCN")]
        public decimal ThueTNCN { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Thực Lĩnh")]
        public decimal ThucLinh { get; set; } = 0;

        [Display(Name = "Trạng Thái")]
        public TrangThaiBangLuong TrangThai { get; set; } = TrangThaiBangLuong.ChoDuyet;

        [Display(Name = "Ngày Tạo")]
        public DateTime NgayTao { get; set; } = DateTime.Now;

        public int NhanVienId { get; set; }
        public NhanVien? NhanVien { get; set; }

        public ICollection<PhuCap> PhuCaps { get; set; } = new List<PhuCap>();
    }
}