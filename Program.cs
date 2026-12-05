using UniversityDbApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversityDbApp.Data;
using UniversityDbApp.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection орнатылмаған.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity жүйесін қосу
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.User.RequireUniqueEmail = true;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(5);
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Cookie баптаулары
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
});

builder.Services.AddScoped<ProfileImageService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Рөлдерді автоматты түрде құру
await IdentitySeeder.SeedRolesAsync(app.Services);

// Admin аккаунтын автоматты түрде құру
await IdentitySeeder.SeedAdminAsync(app.Services);

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () =>
    "UniversityDbApp: EF Core және SQL Server жобасы");

app.MapGet("/departments", async (AppDbContext db) =>
    await db.Departments
        .AsNoTracking()
        .Select(d => new { d.Id, d.Name })
        .ToListAsync())
    .RequireAuthorization();

app.MapGet("/teachers", async (AppDbContext db) =>
    await db.Teachers
        .AsNoTracking()
        .Select(t => new
        {
            t.Id,
            t.FullName,
            t.Subject,
            t.DepartmentId
        })
        .ToListAsync())
    .RequireAuthorization();

// MVC маршруттары
app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

app.Run();
