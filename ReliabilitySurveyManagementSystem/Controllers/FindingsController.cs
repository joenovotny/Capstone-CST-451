using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Data;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Controllers;

[Authorize]
public class FindingsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var findings = await db.Findings
            .Include(finding => finding.Survey)
            .Include(finding => finding.Asset)
            .OrderByDescending(finding => finding.FindingId)
            .ToListAsync();

        return View(findings);
    }

    public async Task<IActionResult> Create(int? surveyId)
    {
        var finding = new Finding
        {
            SurveyId = surveyId ?? 0
        };

        await LoadChoices(finding);
        return View("Edit", finding);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var finding = await db.Findings.FindAsync(id);
        if (finding is null)
        {
            return NotFound();
        }

        await LoadChoices(finding);
        return View(finding);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAssetQuick(
        int surveyId,
        string assetName,
        string? assetType,
        string? manufacturer,
        string? modelNumber,
        string? serialNumber,
        string? assetCondition)
    {
        if (string.IsNullOrWhiteSpace(assetName))
        {
            return BadRequest(new { message = "Asset name is required." });
        }

        // The new asset belongs to the facility selected by the survey.
        var survey = await db.Surveys
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.SurveyId == surveyId);

        if (survey is null)
        {
            return BadRequest(new
            {
                message = "Select a survey before adding an asset."
            });
        }

        var asset = new Asset
        {
            FacilityId = survey.FacilityId,
            AssetName = assetName.Trim(),
            AssetType = assetType?.Trim(),
            Manufacturer = manufacturer?.Trim(),
            ModelNumber = modelNumber?.Trim(),
            SerialNumber = serialNumber?.Trim(),
            AssetCondition = assetCondition
        };

        db.Assets.Add(asset);
        await db.SaveChangesAsync();

        return Json(new
        {
            assetId = asset.AssetId,
            assetName = asset.AssetName
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Finding finding)
    {
        if (!ModelState.IsValid)
        {
            await LoadChoices(finding);
            return View("Edit", finding);
        }

        if (finding.FindingId == 0)
        {
            db.Add(finding);
        }
        else
        {
            db.Update(finding);
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "Finding saved.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var finding = await db.Findings.FindAsync(id);
        if (finding is not null)
        {
            db.Remove(finding);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadChoices(Finding finding)
    {
        var surveys = await db.Surveys
            .OrderByDescending(survey => survey.SurveyDate)
            .ToListAsync();

        var assets = await db.Assets
            .OrderBy(asset => asset.AssetName)
            .ToListAsync();

        ViewBag.Surveys = new SelectList(
            surveys,
            "SurveyId",
            "SurveyTitle",
            finding.SurveyId);

        ViewBag.Assets = new SelectList(
            assets,
            "AssetId",
            "AssetName",
            finding.AssetId);
    }
}
