using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;
using SalaryManagementApp.Models;

namespace SalaryManagementApp.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(SalaryDbContext db)
        {
            // ── Chỉ seed nếu chưa có dữ liệu ────────────────
            if (await db.NhanViens.AnyAsync()) return;

            // ── Đảm bảo 4 phòng ban gốc tồn tại ─────────────
            if (!await db.PhongBans.AnyAsync())
                {
                    db.PhongBans.AddRange(
                        new PhongBan
                        {
                            TenPhongBan = "Kỹ Thuật",
                            MoTa = "Phòng phát triển phần mềm & hạ tầng IT",
                            NgayThanhLap = new DateTime(2020, 1, 1)
                        },
                        new PhongBan
                        {
                            TenPhongBan = "Nhân Sự",
                            MoTa = "Phòng quản lý nhân sự & tuyển dụng",
                            NgayThanhLap = new DateTime(2020, 1, 1)
                        },
                        new PhongBan
                        {
                            TenPhongBan = "Kế Toán",
                            MoTa = "Phòng tài chính kế toán",
                            NgayThanhLap = new DateTime(2020, 1, 1)
                        },
                        new PhongBan
                        {
                            TenPhongBan = "Kinh Doanh",
                            MoTa = "Phòng kinh doanh & marketing",
                            NgayThanhLap = new DateTime(2020, 3, 1)
                        }
                    );

                    await db.SaveChangesAsync();
            }

            var phongBanIds = await db.PhongBans
            .OrderBy(p => p.PhongBanId)
            .Select(p => p.PhongBanId)
            .ToListAsync();

            // ── Dữ liệu mẫu đa dạng ──────────────────────────
            var hoList = new[] {
                "Nguyễn","Trần","Lê","Phạm","Hoàng","Huỳnh","Phan","Vũ","Võ","Đặng",
                "Bùi","Đỗ","Hồ","Ngô","Dương","Lý","Đinh","Lưu","Cao","Tô"
            };
            var tenDemNam = new[] { "Văn","Hữu","Minh","Quốc","Đức","Công","Anh","Thanh","Trung","Tuấn" };
            var tenDemNu  = new[] { "Thị","Ngọc","Minh","Như","Phương","Thanh","Thu","Mai","Hồng","Kim" };
            var tenNam = new[] {
                "An","Bình","Cường","Dũng","Em","Phong","Giang","Hùng","Khánh","Long",
                "Mạnh","Nam","Phúc","Quân","Sơn","Tài","Uy","Vinh","Xuân","Yên"
            };
            var tenNu = new[] {
                "An","Bình","Chi","Dung","Em","Lan","Giang","Hà","Khánh","Linh",
                "Mai","Ngân","Phượng","Quỳnh","Sương","Thảo","Uyên","Vân","Xuân","Yến"
            };

            var chucVuTheoPhong = new Dictionary<int, string[]>
            {
                [1] = new[] { "Backend Developer","Frontend Developer","Fullstack Developer","DevOps Engineer","QA Engineer","Tech Lead","Mobile Developer","Data Engineer","System Admin","UX/UI Designer" },
                [2] = new[] { "HR Executive","HR Manager","Tuyển dụng viên","C&B Specialist","Training Specialist","HR Director","Hành chính viên","Trưởng phòng HC","Payroll Specialist","HRBP" },
                [3] = new[] { "Kế toán viên","Kế toán tổng hợp","Kế toán công nợ","Kế toán thuế","Kế toán kho","Kiểm toán nội bộ","Trưởng phòng KT","Kế toán trưởng","Tài chính viên","Ngân quỹ" },
                [4] = new[] { "Sales Executive","Sales Manager","Account Manager","Business Developer","Marketing Specialist","Digital Marketing","Brand Manager","Sales Director","KAM","Marketing Manager" },
            };

            var luongTheoChucVu = new Dictionary<string, decimal>
            {
                ["Tech Lead"]           = 35_000_000,
                ["HR Director"]         = 38_000_000,
                ["Trưởng phòng KT"]     = 36_000_000,
                ["Kế toán trưởng"]      = 34_000_000,
                ["Sales Director"]      = 40_000_000,
                ["HR Manager"]          = 28_000_000,
                ["Brand Manager"]       = 30_000_000,
                ["Trưởng phòng HC"]     = 26_000_000,
                ["KAM"]                 = 28_000_000,
                ["Data Engineer"]       = 28_000_000,
                ["DevOps Engineer"]     = 26_000_000,
                ["Backend Developer"]   = 22_000_000,
                ["Frontend Developer"]  = 20_000_000,
                ["Fullstack Developer"]= 24_000_000,
                ["Mobile Developer"]    = 22_000_000,
                ["System Admin"]        = 18_000_000,
                ["QA Engineer"]         = 18_000_000,
                ["UX/UI Designer"]      = 20_000_000,
                ["Business Developer"]  = 24_000_000,
                ["Sales Manager"]       = 26_000_000,
                ["Account Manager"]     = 22_000_000,
                ["Sales Executive"]     = 16_000_000,
                ["Marketing Specialist"]= 18_000_000,
                ["Digital Marketing"]   = 17_000_000,
                ["Marketing Manager"]   = 25_000_000,
                ["HR Executive"]        = 15_000_000,
                ["C&B Specialist"]      = 18_000_000,
                ["Training Specialist"] = 17_000_000,
                ["HRBP"]                = 20_000_000,
                ["Tuyển dụng viên"]     = 15_000_000,
                ["Hành chính viên"]     = 13_000_000,
                ["Payroll Specialist"]  = 18_000_000,
                ["Kế toán viên"]        = 15_000_000,
                ["Kế toán tổng hợp"]    = 17_000_000,
                ["Kế toán công nợ"]     = 16_000_000,
                ["Kế toán thuế"]        = 17_000_000,
                ["Kế toán kho"]         = 14_000_000,
                ["Kiểm toán nội bộ"]    = 20_000_000,
                ["Tài chính viên"]      = 16_000_000,
                ["Ngân quỹ"]            = 13_000_000,
            };

            var diaChiList = new[] {
                "12 Nguyễn Huệ, Q.1, TP.HCM",
                "34 Lê Lợi, Q.1, TP.HCM",
                "56 Trần Hưng Đạo, Q.5, TP.HCM",
                "78 Đinh Tiên Hoàng, Q.Bình Thạnh, TP.HCM",
                "90 Cộng Hòa, Q.Tân Bình, TP.HCM",
                "15 Hoàng Diệu, Q.4, TP.HCM",
                "23 Võ Văn Tần, Q.3, TP.HCM",
                "45 Nguyễn Thị Minh Khai, Q.3, TP.HCM",
                "67 Pasteur, Q.1, TP.HCM",
                "89 Hai Bà Trưng, Q.1, TP.HCM",
                "11 Lý Thường Kiệt, Q.10, TP.HCM",
                "22 Sư Vạn Hạnh, Q.10, TP.HCM",
                "33 Ba Tháng Hai, Q.10, TP.HCM",
                "44 Nguyễn Trãi, Q.5, TP.HCM",
                "55 Trần Phú, Q.5, TP.HCM",
                "14 Hoàn Kiếm, Hà Nội",
                "28 Đống Đa, Hà Nội",
                "36 Cầu Giấy, Hà Nội",
                "50 Thanh Xuân, Hà Nội",
                "72 Long Biên, Hà Nội",
            };

            // Phân bổ nhân viên theo phòng: KT 32, NS 20, KeToan 22, KD 26
            var phanBo = new[]
            {
                (PhongBanId: phongBanIds[0], SoLuong: 32),
                (PhongBanId: phongBanIds[1], SoLuong: 20),
                (PhongBanId: phongBanIds[2], SoLuong: 22),
                (PhongBanId: phongBanIds[3], SoLuong: 26),
            };

            var rand    = new Random(42); // Seed cố định → kết quả nhất quán
            var nhanViens = new List<NhanVien>();
            int stt     = 1;
            var emailSet = new HashSet<string>();

            foreach (var (phongBanId, soLuong) in phanBo)
            {
                var chucVuArr = chucVuTheoPhong[phongBanId];

                for (int i = 0; i < soLuong; i++)
                {
                    bool isNam   = rand.Next(2) == 0;
                    string ho    = hoList[rand.Next(hoList.Length)];
                    string tenDem = isNam
                        ? tenDemNam[rand.Next(tenDemNam.Length)]
                        : tenDemNu[rand.Next(tenDemNu.Length)];
                    string ten   = isNam
                        ? tenNam[rand.Next(tenNam.Length)]
                        : tenNu[rand.Next(tenNu.Length)];
                    string hoTen = $"{ho} {tenDem} {ten}";

                    // Email không trùng
                    string baseEmail = $"{RemoveDiacritics(ten).ToLower()}.{RemoveDiacritics(ho).ToLower()}";
                    string email     = $"{baseEmail}@aofcompany.vn";
                    int    emailIdx  = 1;
                    while (emailSet.Contains(email))
                        email = $"{baseEmail}{emailIdx++}@aofcompany.vn";
                    emailSet.Add(email);

                    string chucVu  = chucVuArr[i % chucVuArr.Length];
                    decimal luong  = luongTheoChucVu.TryGetValue(chucVu, out var l) ? l : 15_000_000;
                    // Dao động ±10% ngẫu nhiên, làm tròn 500k
                    decimal delta  = (decimal)(rand.NextDouble() * 0.2 - 0.1);
                    luong = Math.Round(luong * (1 + delta) / 500_000) * 500_000;

                    // Ngày sinh: 22–45 tuổi
                    int age       = rand.Next(22, 46);
                    var ngaySinh  = DateTime.Today.AddYears(-age)
                                        .AddDays(-rand.Next(0, 365));

                    // Ngày vào làm: 1–5 năm trước
                    var ngayVao   = DateTime.Today
                                        .AddYears(-rand.Next(0, 5))
                                        .AddMonths(-rand.Next(0, 12))
                                        .AddDays(-rand.Next(0, 28));

                    // Trạng thái: 90% đang làm
                    bool trangThai = rand.Next(10) > 0;

                    nhanViens.Add(new NhanVien
                    {
                        MaNhanVien  = $"NV{stt:D4}",
                        HoTen       = hoTen,
                        Email       = email,
                        SoDienThoai = $"0{rand.Next(3,9)}{rand.Next(10_000_000,99_999_999)}",
                        NgaySinh    = ngaySinh,
                        GioiTinh    = isNam,
                        DiaChi      = diaChiList[rand.Next(diaChiList.Length)],
                        ChucVu      = chucVu,
                        LuongCoBan  = luong,
                        NgayVaoLam  = ngayVao,
                        TrangThai   = trangThai,
                        PhongBanId  = phongBanId,
                    });

                    stt++;
                }
            }

            db.NhanViens.AddRange(nhanViens);
            await db.SaveChangesAsync();

            Console.WriteLine($"[DataSeeder] ✅ Đã seed {nhanViens.Count} nhân viên thành công.");
        }

        // ── Bỏ dấu tiếng Việt để tạo email ──────────────────
        private static string RemoveDiacritics(string text)
        {
            var map = new Dictionary<string, string>
            {
                {"à","a"},{"á","a"},{"ả","a"},{"ã","a"},{"ạ","a"},
                {"ă","a"},{"ằ","a"},{"ắ","a"},{"ẳ","a"},{"ẵ","a"},{"ặ","a"},
                {"â","a"},{"ầ","a"},{"ấ","a"},{"ẩ","a"},{"ẫ","a"},{"ậ","a"},
                {"è","e"},{"é","e"},{"ẻ","e"},{"ẽ","e"},{"ẹ","e"},
                {"ê","e"},{"ề","e"},{"ế","e"},{"ể","e"},{"ễ","e"},{"ệ","e"},
                {"ì","i"},{"í","i"},{"ỉ","i"},{"ĩ","i"},{"ị","i"},
                {"ò","o"},{"ó","o"},{"ỏ","o"},{"õ","o"},{"ọ","o"},
                {"ô","o"},{"ồ","o"},{"ố","o"},{"ổ","o"},{"ỗ","o"},{"ộ","o"},
                {"ơ","o"},{"ờ","o"},{"ớ","o"},{"ở","o"},{"ỡ","o"},{"ợ","o"},
                {"ù","u"},{"ú","u"},{"ủ","u"},{"ũ","u"},{"ụ","u"},
                {"ư","u"},{"ừ","u"},{"ứ","u"},{"ử","u"},{"ữ","u"},{"ự","u"},
                {"ỳ","y"},{"ý","y"},{"ỷ","y"},{"ỹ","y"},{"ỵ","y"},
                {"đ","d"},
                {"À","A"},{"Á","A"},{"Ả","A"},{"Ã","A"},{"Ạ","A"},
                {"Ă","A"},{"Ằ","A"},{"Ắ","A"},{"Ẳ","A"},{"Ẵ","A"},{"Ặ","A"},
                {"Â","A"},{"Ầ","A"},{"Ấ","A"},{"Ẩ","A"},{"Ẫ","A"},{"Ậ","A"},
                {"È","E"},{"É","E"},{"Ẻ","E"},{"Ẽ","E"},{"Ẹ","E"},
                {"Ê","E"},{"Ề","E"},{"Ế","E"},{"Ể","E"},{"Ễ","E"},{"Ệ","E"},
                {"Ì","I"},{"Í","I"},{"Ỉ","I"},{"Ĩ","I"},{"Ị","I"},
                {"Ò","O"},{"Ó","O"},{"Ỏ","O"},{"Õ","O"},{"Ọ","O"},
                {"Ô","O"},{"Ồ","O"},{"Ố","O"},{"Ổ","O"},{"Ỗ","O"},{"Ộ","O"},
                {"Ơ","O"},{"Ờ","O"},{"Ớ","O"},{"Ở","O"},{"Ỡ","O"},{"Ợ","O"},
                {"Ù","U"},{"Ú","U"},{"Ủ","U"},{"Ũ","U"},{"Ụ","U"},
                {"Ư","U"},{"Ừ","U"},{"Ứ","U"},{"Ử","U"},{"Ữ","U"},{"Ự","U"},
                {"Ỳ","Y"},{"Ý","Y"},{"Ỷ","Y"},{"Ỹ","Y"},{"Ỵ","Y"},
                {"Đ","D"},
            };

            foreach (var kv in map)
                text = text.Replace(kv.Key, kv.Value);

            return new string(text.Where(c => char.IsLetterOrDigit(c)).ToArray());
        }
    }
}