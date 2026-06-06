using Microsoft.EntityFrameworkCore;
using SalaryManagementApp.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SalaryDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Tăng giới hạn body size cho upload ảnh base64
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.ValueLengthLimit             = 10 * 1024 * 1024; // 10MB
    options.MultipartBodyLengthLimit     = 10 * 1024 * 1024;
    options.MemoryBufferThreshold        = 10 * 1024 * 1024;
});
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 10 * 1024 * 1024; // 10MB
});

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SalaryDbContext>();

    try
    {
        Console.WriteLine("=== BAT DAU MIGRATE ===");
        await db.Database.MigrateAsync();
        Console.WriteLine("=== MIGRATE XONG ===");
        await DataSeeder.SeedAsync(db);
        Console.WriteLine("=== SEED XONG ===");
    }
    catch (Exception ex)
    {
        Console.WriteLine("=== LOI ===");
        Console.WriteLine(ex.ToString());

        if (ex.InnerException != null)
        {
            Console.WriteLine("=== INNER ===");
            Console.WriteLine(ex.InnerException.ToString());
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();

app.UseRouting();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=NguoiDung}/{action=DangNhap}/{id?}");

app.Run();

// using Microsoft.AspNetCore.Identity;
// using Microsoft.EntityFrameworkCore;
// using SalaryManagementApp.Data;
// using SalaryManagementApp.Models;

// var builder = WebApplication.CreateBuilder(args);

// // ── DbContext + Identity ──────────────────────────────────
// builder.Services.AddDbContext<SalaryDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
// {
//     // Cấu hình password
//     options.Password.RequireDigit           = true;
//     options.Password.RequiredLength         = 6;
//     options.Password.RequireUppercase       = false;
//     options.Password.RequireNonAlphanumeric = false;

//     // Cấu hình lockout
//     options.Lockout.DefaultLockoutTimeSpan  = TimeSpan.FromMinutes(5);
//     options.Lockout.MaxFailedAccessAttempts = 5;

//     // Username cho phép tiếng Anh + số + dấu chấm/gạch dưới
//     options.User.AllowedUserNameCharacters  =
//         "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789._-";
// })
// .AddEntityFrameworkStores<SalaryDbContext>()
// .AddDefaultTokenProviders();

// // ── Cookie login ──────────────────────────────────────────
// builder.Services.ConfigureApplicationCookie(options =>
// {
//     options.LoginPath        = "/Auth/Login";
//     options.LogoutPath       = "/Auth/Logout";
//     options.AccessDeniedPath = "/Auth/Login";
//     options.ExpireTimeSpan   = TimeSpan.FromHours(8);
//     options.SlidingExpiration = true;
//     options.Cookie.HttpOnly  = true;
//     options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
// });

// builder.Services.AddControllersWithViews();

// var app = builder.Build();

// // ── Seed dữ liệu ─────────────────────────────────────────
// using (var scope = app.Services.CreateScope())
// {
//     var db          = scope.ServiceProvider.GetRequiredService<SalaryDbContext>();
//     var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
//     var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

//     try
//     {
//         await db.Database.MigrateAsync();
//         await DataSeeder.SeedAsync(db);
//         await IdentitySeeder.SeedAsync(userManager, roleManager);
//     }
//     catch (Exception ex)
//     {
//         var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
//         logger.LogError(ex, "[Seeder] Lỗi: {Message}", ex.Message);
//     }
// }

// // ── Middleware ────────────────────────────────────────────
// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Home/Error");
//     app.UseHsts();
// }

// app.UseHttpsRedirection();
// app.UseStaticFiles();
// app.UseRouting();
// app.UseAuthentication(); // Phải trước UseAuthorization
// app.UseAuthorization();

// app.MapControllerRoute(
//     name: "default",
//     pattern: "{controller=Home}/{action=Index}/{id?}");

// app.Run();
