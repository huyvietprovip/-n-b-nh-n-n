using demo3.DataAccess;
using demo3.Models;
using demo3.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

// ================= 1. CẤU HÌNH GIỚI HẠN UPLOAD (FIX LỖI RESET) =================
// Tăng giới hạn cho Kestrel (Server chạy ứng dụng)
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 100 * 1024 * 1024; // 100 MB
});

// Tăng giới hạn cho Form Options (Dành cho upload ảnh qua Form)
builder.Services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartBodyLengthLimit = 100 * 1024 * 1024; // 100 MB
});

// ================= DB =================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ================= IDENTITY =================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    // 🔥 password config
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddDefaultUI();

// ================= COOKIE (🔥 FIX CHÍNH Ở ĐÂY) =================
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";

    // 🔥 FIX SESSION
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;

    // 🔥 QUAN TRỌNG: đảm bảo cookie luôn fresh
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// ================= MVC =================
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// ================= REPOSITORY =================

var app = builder.Build();

// ================= MIDDLEWARE =================
app.UseStaticFiles();
app.UseRouting();

// 🔥 QUAN TRỌNG: phải đúng thứ tự
app.UseAuthentication();
app.UseAuthorization();

// ================= ROUTE =================

// login đẹp
app.MapGet("/login", context =>
{
    context.Response.Redirect("/Identity/Account/Login");
    return Task.CompletedTask;
});

// register đẹp
app.MapGet("/register", context =>
{
    context.Response.Redirect("/Identity/Account/Register");
    return Task.CompletedTask;
});

// AREA
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// DEFAULT
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 🔥 bắt buộc cho Identity
app.MapRazorPages();


// ================= SEED ROLE + ADMIN =================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    string adminEmail = "admin@gmail.com";
    string password = "Admin@123";

    // 🔥 CREATE ROLES
    if (!await roleManager.RoleExistsAsync(SD.Role_Admin))
    {
        await roleManager.CreateAsync(new IdentityRole(SD.Role_Admin));
    }

    if (!await roleManager.RoleExistsAsync(SD.Role_Customer))
    {
        await roleManager.CreateAsync(new IdentityRole(SD.Role_Customer));
    }

    // 🔥 CREATE ADMIN
    var user = await userManager.FindByEmailAsync(adminEmail);

    if (user == null)
    {
        user = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "Admin"
        };

        var result = await userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, SD.Role_Admin);
        }
    }
    else
    {
        if (!await userManager.IsInRoleAsync(user, SD.Role_Admin))
        {
            await userManager.AddToRoleAsync(user, SD.Role_Admin);
        }
    }
}

app.Run();