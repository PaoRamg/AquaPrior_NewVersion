using AquaPrior.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace AquaPrior.Data;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<IncidentReview> IncidentReviews => Set<IncidentReview>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<City> Cities => Set<City>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Report>().HasOne(x=>x.Incident).WithMany(x=>x.Reports).HasForeignKey(x=>x.IncidentId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<IncidentReview>().HasOne(x=>x.Incident).WithMany(x=>x.Reviews).HasForeignKey(x=>x.IncidentId);
        b.Entity<City>().HasOne(x=>x.Department).WithMany(x=>x.Cities).HasForeignKey(x=>x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Report>().HasOne(x=>x.City).WithMany(x=>x.Reports).HasForeignKey(x=>x.CityId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<Incident>().HasOne(x=>x.City).WithMany(x=>x.Incidents).HasForeignKey(x=>x.CityId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<Department>().HasIndex(x=>x.Name).IsUnique();
        b.Entity<City>().HasIndex(x=>new { x.DepartmentId, x.Name }).IsUnique();
        b.Entity<City>().Property(x=>x.Latitude).HasPrecision(9, 6);
        b.Entity<City>().Property(x=>x.Longitude).HasPrecision(9, 6);
        b.Entity<Report>().HasIndex(x=>new { x.Type, x.CreatedAt });
        b.Entity<Incident>().HasIndex(x=>new { x.District, x.Status });
    }
}
