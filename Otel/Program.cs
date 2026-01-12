using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Otel.BusinessLayer.Repositories;
using Otel.Data;
using Otel.Data.Entities;
using Otel.Service;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MyContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        // sql => sql.EnableRetryOnFailure(), // Geçici baðlantý hatalarýnda iþlemi otomatik yeniden denemek
        sql => sql.EnableRetryOnFailure(
             maxRetryCount: 5,              // En fazla 5 kez denesin.
             maxRetryDelay: TimeSpan.FromSeconds(10), // Her denemede max 10 sn beklesin
             errorNumbersToAdd: null        // Ek özel hata kodlarý (SQL error numbers)
            )
    );
    options.UseLazyLoadingProxies();
});

builder.Services
    .AddIdentity<AppUser, AppRole>(options =>
    {

        options.Password.RequireDigit = false;              // Parolada 0-9 arasýnda bir sayý gerekir.
        options.Password.RequiredLength = 5;                // Bir parolanýn olmasý gereken minimum uzunluðu alýr veya ayarlar. Varsayýlan olarak 6 ' ya döner.
        options.Password.RequiredUniqueChars = 1;           // Bir parolanýn içermesi gereken en az benzersiz karakter sayýsýný alýr veya ayarlar. Varsayýlan deðer 1 ' dir.
        options.Password.RequireLowercase = true;           // Parolalarýn küçük harf ASCII karakteri içermesi gerektiðini belirten bir bayrak alýr veya ayarlar. Varsayýlan olarak true deðerini alýr.
        options.Password.RequireNonAlphanumeric = true;     // Parolalarýn alfasayýsal olmayan bir karakter içermesi gerektiðini belirten bir bayrak alýr veya ayarlar. Varsayýlan olarak true deðerini alýr.
        options.Password.RequireUppercase = false;          // Parolalarýn büyük harfli bir ASCII karakteri içermesi gerektiðini belirten bir bayrak alýr veya ayarlar. Varsayýlan olarak true deðerini alýr.
        options.User.RequireUniqueEmail = false;            // Uygulamanýn kullanýcýlarý için benzersiz e-postalar gerektirip gerektirmediðini belirten bir bayrak alýr veya ayarlar. Varsayýlan deðer false.

    })
    .AddClaimsPrincipalFactory<ClaimsPrincipalFactory>()
    .AddEntityFrameworkStores<MyContext>()
    .AddErrorDescriber<TurkishIdentityErrorDescriber>()
    .AddDefaultTokenProviders();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";           // Giriþ sayfasý yolu
    options.AccessDeniedPath = "/Account/Denied";   // Yetki yoksa yönlendirme
});



builder.Services.AddTransient<IRoomRepository, RoomRepository>();


var app = builder.Build();


// Seed verilerini uygula
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var db = services.GetRequiredService<MyContext>();
        // 1) Tüm migration'larý uygula
        db.Database.Migrate();

        // 2) Seed verileri yükle (SeedData içinde migrate OLMAMALI)
        SeedData.InitializeAsync(services).GetAwaiter().GetResult();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Veritabaný migrate/seed sýrasýnda hata oluþtu.");
        throw; // Ýstersen kaldýr
    }
}



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
