using Microsoft.EntityFrameworkCore;
using UniversityDbApp.Models;

namespace UniversityDbApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Teacher> Teachers => Set<Teacher>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>().Property(x => x.Name).HasMaxLength(150).IsRequired();
        modelBuilder.Entity<Teacher>().Property(x => x.FullName).HasMaxLength(150).IsRequired();
        modelBuilder.Entity<Teacher>().Property(x => x.Subject).HasMaxLength(150).IsRequired();
        modelBuilder.Entity<Teacher>()
            .HasOne(x => x.Department)
            .WithMany(x => x.Teachers)
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
