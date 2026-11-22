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
        // Configure the database relationships and their delete behavior.
        builder.Entity<User>()
            .HasIndex(user => user.Username)
            .IsUnique();

        builder.Entity<Customer>()
            .HasMany(customer => customer.Facilities)
            .WithOne(facility => facility.Customer)
            .HasForeignKey(facility => facility.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Facility>()
            .HasMany(facility => facility.Assets)
            .WithOne(asset => asset.Facility)
            .HasForeignKey(asset => asset.FacilityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Facility>()
            .HasMany(facility => facility.Surveys)
            .WithOne(survey => survey.Facility)
            .HasForeignKey(survey => survey.FacilityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<User>()
            .HasMany(user => user.Surveys)
            .WithOne(survey => survey.User)
            .HasForeignKey(survey => survey.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Survey>()
            .HasMany(survey => survey.Findings)
            .WithOne(finding => finding.Survey)
            .HasForeignKey(finding => finding.SurveyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Asset>()
            .HasMany(asset => asset.Findings)
            .WithOne(finding => finding.Asset)
            .HasForeignKey(finding => finding.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Finding>()
            .HasMany(finding => finding.Recommendations)
            .WithOne(recommendation => recommendation.Finding)
            .HasForeignKey(recommendation => recommendation.FindingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
