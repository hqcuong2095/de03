using Microsoft.EntityFrameworkCore;
using ShoppingWeb.Data;
using ShoppingWeb.Models;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

builder.Services.AddControllersWithViews();

string? connStr = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connStr))
{
    var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
    if (!string.IsNullOrWhiteSpace(databaseUrl) &&
        (databaseUrl.StartsWith("postgres://") || databaseUrl.StartsWith("postgresql://")))
    {
        var uri = new Uri(databaseUrl);
        var userInfo = uri.UserInfo.Split(':', 2);
        var dbPort = uri.Port > 0 ? uri.Port : 5432;
        connStr = $"Host={uri.Host};Port={dbPort};Database={uri.AbsolutePath.TrimStart('/')};Username={Uri.UnescapeDataString(userInfo[0])};Password={(userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "")};SSL Mode=Require;Trust Server Certificate=true";
    }
}

if (!string.IsNullOrWhiteSpace(connStr))
{
    builder.Services.AddDbContext<ShoppingDbContext>(options =>
        options.UseNpgsql(connStr));
}
else
{
    builder.Services.AddDbContext<ShoppingDbContext>(options =>
        options.UseInMemoryDatabase("banhang"));
}

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShoppingDbContext>();
    for (int attempt = 1; attempt <= 10; attempt++)
    {
        try
        {
            db.Database.EnsureCreated();
            if (!db.DanhMucs.Any())
            {
                db.DanhMucs.AddRange(
                    new DanhMuc { Ma = "DM01", Ten = "Điện thoại" },
                    new DanhMuc { Ma = "DM02", Ten = "Laptop" },
                    new DanhMuc { Ma = "DM03", Ten = "Phụ kiện" }
                );
                db.SanPhams.AddRange(
                    new SanPham { Ma = "SP01", Ten = "iPhone 15 Pro Max", Gia = 34990000, DanhMucMa = "DM01" },
                    new SanPham { Ma = "SP02", Ten = "Samsung Galaxy S24", Gia = 22990000, DanhMucMa = "DM01" },
                    new SanPham { Ma = "SP03", Ten = "MacBook Pro M3", Gia = 49990000, DanhMucMa = "DM02" },
                    new SanPham { Ma = "SP04", Ten = "Dell XPS 15", Gia = 35990000, DanhMucMa = "DM02" },
                    new SanPham { Ma = "SP05", Ten = "Tai nghe AirPods Pro 2", Gia = 5990000, DanhMucMa = "DM03" }
                );
                db.SaveChanges();
            }
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DB init attempt {attempt}/10 failed: {ex.Message}");
            if (attempt == 10) throw;
            Thread.Sleep(2000);
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SanPham}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();