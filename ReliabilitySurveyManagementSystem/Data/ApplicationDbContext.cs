using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<Survey> Surveys => Set<Survey>();
    public DbSet<Finding> Findings => Set<Finding>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<User>().HasIndex(x => x.Username).IsUnique();
        builder.Entity<Customer>().HasMany(x => x.Facilities).WithOne(x => x.Customer).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Facility>().HasMany(x => x.Assets).WithOne(x => x.Facility).HasForeignKey(x => x.FacilityId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Facility>().HasMany(x => x.Surveys).WithOne(x => x.Facility).HasForeignKey(x => x.FacilityId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<User>().HasMany(x => x.Surveys).WithOne(x => x.User).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Survey>().HasMany(x => x.Findings).WithOne(x => x.Survey).HasForeignKey(x => x.SurveyId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Asset>().HasMany(x => x.Findings).WithOne(x => x.Asset).HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Finding>().HasMany(x => x.Recommendations).WithOne(x => x.Finding).HasForeignKey(x => x.FindingId).OnDelete(DeleteBehavior.Cascade);
    }
}
