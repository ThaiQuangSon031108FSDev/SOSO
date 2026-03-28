using InfraManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

var app = builder.Build();

// === TỰ ĐỘNG SEED DỮ LIỆU MẪU ĐỂ ĐI THI ===
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    // Tạo 2 tài khoản mẫu nếu chưa có admin
    if (!context.AppUsers.Any(u => u.Username == "admin"))
    {
        context.AppUsers.AddRange(
            new AppUser { Username = "admin", PasswordHash = "123", Role = Role.Admin },
            new AppUser { Username = "nhanvien", PasswordHash = "123", Role = Role.NhanVien }
        );
        context.SaveChanges();
    }
    
    // Tạo 5 máy móc thiết bị đặc trưng FPT (Dùng mã FPT-DEMO để tránh trùng lặp)
    if (!context.Assets.Any(a => a.AssetCode == "FPT-DEMO-001"))
    {
        context.Assets.AddRange(
            new Asset { AssetCode = "FPT-DEMO-001", Name = "Màn hình Dell 24 inch", Category = "Màn hình", Location = "Lab 202", Status = AssetStatus.SanSang },
            new Asset { AssetCode = "FPT-DEMO-002", Name = "Máy chiếu Panasonic", Category = "Máy chiếu", Location = "Phòng 304", Status = AssetStatus.DangSuDung },
            new Asset { AssetCode = "FPT-DEMO-003", Name = "PC Gateway Core i7", Category = "Máy tính bàn", Location = "Lab 101", Status = AssetStatus.Hong },
            new Asset { AssetCode = "FPT-DEMO-004", Name = "Điều hòa Daikin Inverter", Category = "Điều hòa", Location = "Phòng Giáo Viên", Status = AssetStatus.SanSang },
            new Asset { AssetCode = "FPT-DEMO-005", Name = "Mixer Âm Thanh Pioneer", Category = "Thiết bị Âm thanh", Location = "Sảnh chính", Status = AssetStatus.BaoTri }
        );
        context.SaveChanges();
    }
}
// ===========================================

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
