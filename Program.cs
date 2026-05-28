using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Đăng ký DbContext ─────────────────────────────────────
builder.Services.AddDbContext<SalaryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// ── Seed dữ liệu khi khởi động ───────────────────────────
// Tự động chạy 1 lần duy nhất nếu DB chưa có nhân viên
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SalaryDbContext>();
    try
    {
        await db.Database.MigrateAsync(); // Đảm bảo DB & migration đã chạy
        await DataSeeder.SeedAsync(db);   // Seed dữ liệu mẫu
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "[DataSeeder] Lỗi khi seed dữ liệu: {Message}", ex.Message);
    }
}

// ── Middleware pipeline ───────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();