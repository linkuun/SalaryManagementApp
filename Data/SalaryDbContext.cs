// using Microsoft.EntityFrameworkCore;
// using SalaryManagementApp.Models;


// namespace SalaryManagementApp.Data
// { 
//     public class SalaryDbContext : DbContext
//     {
//         public SalaryDbContext(DbContextOptions<SalaryDbContext> options)
//             : base(options) { }
//         public DbSet<SalaryManagementApp.Models.NguoiDung> NguoiDungs { get; set; }

//         public DbSet<NhanVien> NhanViens { get; set; }
//         public DbSet<PhongBan> PhongBans { get; set; }
//         public DbSet<ChamCong> ChamCongs { get; set; }
//         public DbSet<BangLuong> BangLuongs { get; set; }
//         public DbSet<PhuCap> PhuCaps { get; set; }

//         protected override void OnModelCreating(ModelBuilder modelBuilder)
//         {
//             modelBuilder.Entity<PhongBan>().HasData(
//                 new PhongBan { PhongBanId = 1, TenPhongBan = "Kỹ Thuật", MoTa = "Phòng phát triển phần mềm", NgayThanhLap = new DateTime(2020, 1, 1) },
//                 new PhongBan { PhongBanId = 2, TenPhongBan = "Nhân Sự", MoTa = "Phòng quản lý nhân sự", NgayThanhLap = new DateTime(2020, 1, 1) },
//                 new PhongBan { PhongBanId = 3, TenPhongBan = "Kế Toán", MoTa = "Phòng tài chính kế toán", NgayThanhLap = new DateTime(2020, 1, 1) },
//                 new PhongBan { PhongBanId = 4, TenPhongBan = "Kinh Doanh", MoTa = "Phòng kinh doanh & marketing", NgayThanhLap = new DateTime(2020, 1, 1) }
//             );
//         }
//     }
// }

using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Models;

namespace SalaryManagementApp.Data
{
    public class SalaryDbContext : DbContext
    {
        public SalaryDbContext(DbContextOptions<SalaryDbContext> options)
            : base(options)
        {
        }

        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<PhongBan> PhongBans { get; set; }
        public DbSet<ChamCong> ChamCongs { get; set; }
        public DbSet<BangLuong> BangLuongs { get; set; }
        public DbSet<PhuCap> PhuCaps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NhanVien>()
                .HasIndex(x => x.MaNhanVien)
                .IsUnique();

            modelBuilder.Entity<NhanVien>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<PhongBan>().HasData(
                new PhongBan
                {
                    PhongBanId = 1,
                    TenPhongBan = "Kỹ Thuật",
                    MoTa = "Phòng phát triển phần mềm",
                    NgayThanhLap = new DateTime(2020, 1, 1)
                },
                new PhongBan
                {
                    PhongBanId = 2,
                    TenPhongBan = "Nhân Sự",
                    MoTa = "Phòng quản lý nhân sự",
                    NgayThanhLap = new DateTime(2020, 1, 1)
                },
                new PhongBan
                {
                    PhongBanId = 3,
                    TenPhongBan = "Kế Toán",
                    MoTa = "Phòng tài chính kế toán",
                    NgayThanhLap = new DateTime(2020, 1, 1)
                },
                new PhongBan
                {
                    PhongBanId = 4,
                    TenPhongBan = "Kinh Doanh",
                    MoTa = "Phòng kinh doanh",
                    NgayThanhLap = new DateTime(2020, 1, 1)
                }
            );
        }
    }
}