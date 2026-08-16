using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();

        // EnsureCreated is suitable for this academic project: it creates the database
        // and tables on the first run, and makes no changes when they already exist.
        await db.Database.EnsureCreatedAsync();

        // Seed the demonstration accounts only when no users are present. This keeps
        // later application starts from inserting duplicate sample records.
        if (await db.Users.AnyAsync()) return;

        var hasher = new PasswordHasher<User>();
        var admin = new User { Username = "admin", FullName = "Project Administrator", Email = "admin@example.com", Role = "Administrator" };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");
        var specialist = new User { Username = "specialist", FullName = "Reliability Specialist", Email = "specialist@example.com", Role = "Specialist" };
        specialist.PasswordHash = hasher.HashPassword(specialist, "Survey123!");
        db.Users.AddRange(admin, specialist);
        await db.SaveChangesAsync();
    }
}
