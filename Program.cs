
using AquaPrior.Data;
using AquaPrior.Models;
using AquaPrior.Repositories;
using AquaPrior.Services;
using AquaPrior.Services.Interfaces;
using AquaPrior.Services.Strategies;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURACIÓN DEL IDIOMA
// ==========================================

var supportedCultures = new[]
{
    new CultureInfo("es-PE")
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("es-PE");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

// ==========================================
// 1. CONFIGURACIÓN MVC
// ==========================================

builder.Services.AddControllersWithViews();

// ==========================================
// 2. CONEXIÓN A SQL SERVER
// ==========================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ==========================================
// 3. CONFIGURACIÓN DE IDENTITY
// ==========================================

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddErrorDescriber<SpanishIdentityErrorDescriber>();

// ==========================================
// 4. CONFIGURACIÓN DE COOKIES
// ==========================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// ==========================================
// 5. REPOSITORIO GENÉRICO
// ==========================================

builder.Services.AddScoped(
    typeof(IRepository<>),
    typeof(Repository<>)
);

// ==========================================
// 6. PATRÓN STRATEGY
// ==========================================

builder.Services.AddScoped<
    IPrioritizationStrategy,
    WeightedPriorityStrategy
>();

// ==========================================
// 7. SERVICIOS DE LA APLICACIÓN
// ==========================================

builder.Services.AddScoped<
    IPrioritizationService,
    PrioritizationService
>();

builder.Services.AddScoped<
    IAuditService,
    AuditService
>();

builder.Services.AddScoped<
    IReportService,
    ReportService
>();

builder.Services.AddScoped<
    IInstitutionalService,
    InstitutionalService
>();

// ==========================================
// 8. CONSTRUCCIÓN DE LA APLICACIÓN
// ==========================================

var app = builder.Build();
app.UseRequestLocalization();

// ==========================================
// 9. CONFIGURACIÓN DEL ENTORNO
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// ==========================================
// 10. AUTENTICACIÓN Y AUTORIZACIÓN
// ==========================================

app.UseAuthentication();

app.UseAuthorization();

// ==========================================
// 11. RUTAS
// ==========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// ==========================================
// 12. MIGRACIONES Y DATOS INICIALES
// ==========================================

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await db.Database.MigrateAsync();

    await SeedData.InitializeAsync(
        scope.ServiceProvider,
        app.Configuration
    );
}

// ==========================================
// 13. EJECUTAR APLICACIÓN
// ==========================================

app.Run();
