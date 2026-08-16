using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Data;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Controllers;

[Authorize(Roles = "Administrator")]
public class UsersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var users = await db.Users
            .OrderBy(user => user.FullName)
            .ToListAsync();

        return View(users);
    }

    public IActionResult Create()
    {
        return View("Edit", new User());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await db.Users.FindAsync(id);
        return user is null ? NotFound() : View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(User user, string? newPassword)
    {
        // The application generates this value instead of accepting it from the form.
        ModelState.Remove(nameof(Models.User.PasswordHash));

        if (user.UserId == 0 && string.IsNullOrWhiteSpace(newPassword))
        {
            ModelState.AddModelError(
                nameof(newPassword),
                "A password is required for a new user.");
        }

        if (!ModelState.IsValid)
        {
            return View("Edit", user);
        }

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            user.PasswordHash = new PasswordHasher<User>()
                .HashPassword(user, newPassword);
        }

        if (user.UserId == 0)
        {
            db.Add(user);
        }
        else
        {
            db.Update(user);
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "User saved.";
        return RedirectToAction(nameof(Index));
    }
}
