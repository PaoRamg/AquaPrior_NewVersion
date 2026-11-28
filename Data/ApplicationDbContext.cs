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
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Report>().HasOne(x=>x.Incident).WithMany(x=>x.Reports).HasForeignKey(x=>x.IncidentId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<IncidentReview>().HasOne(x=>x.Incident).WithMany(x=>x.Reviews).HasForeignKey(x=>x.IncidentId);
        b.Entity<Report>().HasIndex(x=>new { x.Type, x.CreatedAt });
        b.Entity<Incident>().HasIndex(x=>new { x.District, x.Status });
    }
}
