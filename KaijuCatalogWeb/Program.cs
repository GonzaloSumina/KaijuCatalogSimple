
using KaijuCatalogWeb.Data;
using KaijuCatalogWeb.Repositories;
using KaijuCatalogWeb.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<KaijuDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("KaijuDatabase")
        ?? "Data Source=kaijuarchive.db"));

builder.Services.AddScoped<IKaijuRepository, EfCoreKaijuRepository>();
builder.Services.AddScoped<KaijuService>();

var app = builder.Build();

// Crear la base de datos si todavía no existe.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<KaijuDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
