using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Data;

namespace ReliabilitySurveyManagementSystem.Controllers;
[Authorize]
public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Customers = await db.Customers.CountAsync(); ViewBag.Facilities = await db.Facilities.CountAsync();
        ViewBag.Assets = await db.Assets.CountAsync(); ViewBag.OpenRecommendations = await db.Recommendations.CountAsync(x => x.Status == "Open");
        return View(await db.Surveys.Include(x => x.Facility).OrderByDescending(x => x.SurveyDate).Take(5).ToListAsync());
    }
}
