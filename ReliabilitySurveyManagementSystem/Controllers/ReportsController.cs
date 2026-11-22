using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Data;

namespace ReliabilitySurveyManagementSystem.Controllers;

[Authorize]
public class ReportsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        // Create the two summary groups displayed at the top of the report.
        ViewBag.Severity = await db.Findings
            .GroupBy(finding => finding.Severity)
            .Select(group => new
            {
                Label = group.Key,
                Count = group.Count()
            })
            .ToListAsync();

        ViewBag.Status = await db.Recommendations
            .GroupBy(recommendation => recommendation.Status)
            .Select(group => new
            {
                Label = group.Key,
                Count = group.Count()
            })
            .ToListAsync();

        var surveys = await db.Surveys
            .Include(survey => survey.Facility)
            .Include(survey => survey.Findings)
            .ThenInclude(finding => finding.Recommendations)
            .OrderByDescending(survey => survey.SurveyDate)
            .ToListAsync();

        return View(surveys);
    }
}
