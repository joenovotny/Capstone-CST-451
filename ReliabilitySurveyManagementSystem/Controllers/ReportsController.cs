using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;using ReliabilitySurveyManagementSystem.Data;
namespace ReliabilitySurveyManagementSystem.Controllers;
[Authorize]public class ReportsController(ApplicationDbContext db):Controller
{
 public async Task<IActionResult>Index(){ViewBag.Severity=await db.Findings.GroupBy(x=>x.Severity).Select(g=>new{Label=g.Key,Count=g.Count()}).ToListAsync();ViewBag.Status=await db.Recommendations.GroupBy(x=>x.Status).Select(g=>new{Label=g.Key,Count=g.Count()}).ToListAsync();return View(await db.Surveys.Include(x=>x.Facility).Include(x=>x.Findings).ThenInclude(x=>x.Recommendations).OrderByDescending(x=>x.SurveyDate).ToListAsync());}
}
