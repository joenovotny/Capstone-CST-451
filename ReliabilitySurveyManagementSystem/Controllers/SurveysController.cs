using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Data;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Controllers;

[Authorize]
public class SurveysController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var surveys = await db.Surveys
            .Include(survey => survey.Facility)
            .Include(survey => survey.User)
            .OrderByDescending(survey => survey.SurveyDate)
            .ToListAsync();

        return View(surveys);
    }

    public async Task<IActionResult> Create()
    {
        await LoadFacilities();
        return View("Edit", new Survey());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var survey = await db.Surveys.FindAsync(id);
        if (survey is null)
        {
            return NotFound();
        }

        await LoadFacilities(survey.FacilityId);
        return View(survey);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Survey survey)
    {
        // Assign the survey to the authenticated user instead of trusting form data.
        survey.UserId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (!ModelState.IsValid)
        {
            await LoadFacilities(survey.FacilityId);
            return View("Edit", survey);
        }

        if (survey.SurveyId == 0)
        {
            db.Add(survey);
        }
        else
        {
            db.Update(survey);
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "Survey saved.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var survey = await db.Surveys.FindAsync(id);
        if (survey is not null)
        {
            db.Remove(survey);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadFacilities(int? selectedId = null)
    {
        var facilities = await db.Facilities
            .OrderBy(facility => facility.FacilityName)
            .ToListAsync();

        ViewBag.Facilities = new SelectList(
            facilities,
            "FacilityId",
            "FacilityName",
            selectedId);
    }
}
