using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Data;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Controllers;

[Authorize]
public class RecommendationsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var recommendations = await db.Recommendations
            .Include(item => item.Finding)
            .ThenInclude(finding => finding!.Asset)
            .OrderBy(item => item.Status)
            .ThenBy(item => item.Priority)
            .ToListAsync();

        return View(recommendations);
    }

    public async Task<IActionResult> Create(int? findingId)
    {
        await LoadFindings(findingId ?? 0);
        return View("Edit", new Recommendation
        {
            FindingId = findingId ?? 0
        });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var recommendation = await db.Recommendations.FindAsync(id);
        if (recommendation is null)
        {
            return NotFound();
        }

        await LoadFindings(recommendation.FindingId);
        return View(recommendation);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Recommendation recommendation)
    {
        if (!ModelState.IsValid)
        {
            await LoadFindings(recommendation.FindingId);
            return View("Edit", recommendation);
        }

        if (recommendation.RecommendationId == 0)
        {
            db.Add(recommendation);
        }
        else
        {
            db.Update(recommendation);
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "Recommendation saved.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var recommendation = await db.Recommendations.FindAsync(id);
        if (recommendation is not null)
        {
            db.Remove(recommendation);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadFindings(int selectedId = 0)
    {
        var findings = await db.Findings
            .Include(finding => finding.Asset)
            .ToListAsync();

        var choices = findings.Select(finding => new
        {
            finding.FindingId,
            Name = $"#{finding.FindingId} - {finding.Asset?.AssetName}"
        });

        ViewBag.Findings = new SelectList(
            choices,
            "FindingId",
            "Name",
            selectedId);
    }
}
