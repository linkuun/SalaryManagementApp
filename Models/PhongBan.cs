using System.ComponentModel.DataAnnotations;

namespace SalaryManagementApp.Models
{
    public class PhongBan
    {
        public int PhongBanId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Tên Phòng Ban")]
        public string TenPhongBan { get; set; } = "";

        [StringLength(200)]
        [Display(Name = "Mô Tả")]
        public string? MoTa { get; set; }

        [Display(Name = "Ngày Thành Lập")]
        public DateTime NgayThanhLap { get; set; } = DateTime.Now;

        public ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
    }
}