using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Data;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Controllers;

[Authorize]
public class AssetsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var assets = await db.Assets
            .Include(asset => asset.Facility)
            .OrderBy(asset => asset.AssetName)
            .ToListAsync();

        return View(assets);
    }

    public async Task<IActionResult> Create()
    {
        await LoadFacilities();
        return View("Edit", new Asset());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var asset = await db.Assets.FindAsync(id);
        if (asset is null)
        {
            return NotFound();
        }

        await LoadFacilities(asset.FacilityId);
        return View(asset);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Asset asset)
    {
        if (!ModelState.IsValid)
        {
            await LoadFacilities(asset.FacilityId);
            return View("Edit", asset);
        }

        if (asset.AssetId == 0)
        {
            db.Add(asset);
        }
        else
        {
            db.Update(asset);
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "Asset saved.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var asset = await db.Assets.FindAsync(id);
        if (asset is not null)
        {
            db.Remove(asset);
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
