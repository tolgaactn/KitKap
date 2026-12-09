using KitKap.DataAccess.Contexts;
using Microsoft.EntityFrameworkCore;
using KitKap.Service.Extensions;
using KitKap.MvcUI.SeedData;
using KitKap.DataAccess.Identity;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<KitKapDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("ConnStr"))
);
builder.Services.AddExtensions(builder.Configuration, builder.Environment);
builder.Services.AddSession();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// OTOMATIK MIGRATION VE SEEDING
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        // Migration
        var context = services.GetRequiredService<KitKapDbContext>();
        await context.Database.MigrateAsync();
        logger.LogInformation("✅ Migration başarıyla tamamlandı");

        // Rolleri oluştur (RoleSeeder)
        await RoleSeeder.SeedRolesAsync(services);
        logger.LogInformation("✅ Roller oluşturuldu");

        // Admin'i Admin rolüne ata
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var adminId = "a1b2c3d4-e5f6-4a5b-8c9d-0e1f2a3b4c5d";
        var adminUser = await userManager.FindByIdAsync(adminId);

        if (adminUser != null)
        {
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation("✅ Admin kullanıcı Admin rolüne atandı");
            }
            else
            {
                logger.LogInformation("Admin kullanıcı zaten Admin rolünde");
            }
        }
        else
        {
            logger.LogWarning("⚠️ Admin kullanıcı bulunamadı!");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ Migration veya seeding sırasında hata: {Message}", ex.Message);
        throw;
    }
}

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
app.UseSession();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();