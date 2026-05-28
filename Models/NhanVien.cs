using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalaryManagementApp.Models
{
    public class NhanVien
    {
        public int NhanVienId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Họ Tên")]
        public string HoTen { get; set; } = "";

        [Required, StringLength(20)]
        [Display(Name = "Mã Nhân Viên")]
        public string MaNhanVien { get; set; } = "";

        [Required, EmailAddress, StringLength(150)]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [StringLength(15)]
        [Display(Name = "Số Điện Thoại")]
        public string? SoDienThoai { get; set; }

        [Display(Name = "Ngày Sinh")]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Giới Tính")]
        public bool GioiTinh { get; set; } = true;

        [StringLength(200)]
        [Display(Name = "Địa Chỉ")]
        public string? DiaChi { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Chức Vụ")]
        public string ChucVu { get; set; } = "";

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Lương Cơ Bản")]
        public decimal LuongCoBan { get; set; }

        [Display(Name = "Ngày Vào Làm")]
        public DateTime NgayVaoLam { get; set; } = DateTime.Now;

        [Display(Name = "Trạng Thái")]
        public bool TrangThai { get; set; } = true;

        [Display(Name = "Phòng Ban")]
        public int PhongBanId { get; set; }
        public PhongBan? PhongBan { get; set; }

        public ICollection<ChamCong> ChamCongs { get; set; } = new List<ChamCong>();
        public ICollection<BangLuong> BangLuongs { get; set; } = new List<BangLuong>();
    }
}