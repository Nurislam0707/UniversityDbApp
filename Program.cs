using Microsoft.EntityFrameworkCore;
using UniversityDbApp.Data;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection орнатылмаған.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
var app = builder.Build();
app.MapGet("/", () => "UniversityDbApp: EF Core және SQL Server жобасы");
app.MapGet("/departments", async (AppDbContext db) =>
    await db.Departments.AsNoTracking().Select(d => new { d.Id, d.Name }).ToListAsync());
app.MapGet("/teachers", async (AppDbContext db) =>
    await db.Teachers.AsNoTracking().Select(t => new { t.Id, t.FullName, t.Subject, t.DepartmentId }).ToListAsync());
app.Run();
