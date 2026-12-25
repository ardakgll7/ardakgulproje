using ardakgulproje.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ardakgulproje.Data; 

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<ardakgulproje.Data.AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    ));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); 
app.UseAuthorization();  

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ardakgulproje.Data.AppDbContext>();

    
    context.Database.EnsureCreated();

    if (!context.Kullanicilar.Any())
    {
        context.Kullanicilar.AddRange(
            new ardakgulproje.Models.Kullanici { AdSoyad = "Sistem Yöneticisi", Eposta = "admin@zimmet.com", Sifre = "123", Rol = "Admin" },
            new ardakgulproje.Models.Kullanici { AdSoyad = "Ahmet Yılmaz", Eposta = "ahmet@zimmet.com", Sifre = "123", Rol = "User" }
        );
        context.SaveChanges();
    }
}
app.Run();