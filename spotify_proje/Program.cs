using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using spotify_proje.Models;
using spotify_proje.Data;
using Microsoft.Extensions.DependencyInjection;
using spotify_proje.Helpers;

var builder = WebApplication.CreateBuilder(args);

// ✨ DbContext servisini önce ekle
builder.Services.AddDbContext<AddDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔐 Identity servislerini ekle
builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<AddDbContext>()
    .AddDefaultTokenProviders();

// Oturum vs. diğer servisleri ekle
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

var app = builder.Build();

// 🔎 SHA256 ile test amaçlı hash'i yazdır

// 🔐 Seed işlemleri başlat
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AddDbContext>();

    // ❗ Migration aktif etmek istersen burayı aç
    // db.Database.Migrate();

    // 🧪 Mevcut tabloları logla
    var tableNames = db.Model.GetEntityTypes().Select(t => t.GetTableName()).Distinct();
    Console.WriteLine("🎯 Mevcut Tablolar:");
    foreach (var name in tableNames)
    {
        Console.WriteLine($"🧩 {name}");
    }

    // ✅ Custom Admin seed (SHA256 hash ile)
    if (!db.Admins.Any())
    {
        db.Admins.Add(new Admin
        {
            Id = 1,
            Username = "umut",
            PasswordHash = PasswordHasher.Hash("2") // şifre: "1"
        });
        db.SaveChanges();
        Console.WriteLine("🛠️ Custom Admin eklendi: umut");
    }

    // ✅ Identity Admin kullanıcı ve rol ekle
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
        Console.WriteLine("🔐 Rol 'Admin' oluşturuldu");
    }

    var identityUser = await userManager.FindByNameAsync("umut_identity");
    if (identityUser == null)
    {
        var newUser = new User
        {
            UserName = "umut_identity",
            Email = "umut@example.com"
        };

        var result = await userManager.CreateAsync(newUser, "Password123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(newUser, "Admin");
            Console.WriteLine("👤 Identity Admin kullanıcı oluşturuldu: umut_identity");
        }
        else
        {
            Console.WriteLine("❌ Kullanıcı oluşturulamadı:");
            foreach (var error in result.Errors)
                Console.WriteLine($"   - {error.Description}");
        }
    }
}

// 📦 Statik dosyaları sunmak için
app.UseStaticFiles();

// 🔁 Routing sistemini aktif et
app.UseRouting();

// 🔐 Oturum ve yetkilendirme sistemini ekle
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

// 🗺️ Default route tanımı
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// 🚀 Uygulamayı başlat
app.Run();
