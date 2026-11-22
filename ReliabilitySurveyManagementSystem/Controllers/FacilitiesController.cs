using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Data;
using ReliabilitySurveyManagementSystem.Models;

namespace ReliabilitySurveyManagementSystem.Controllers;

[Authorize]
public class FacilitiesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? searchTerm)
    {
        var facilityQuery = db.Facilities
            .Include(facility => facility.Customer)
            .AsQueryable();

        // Search both the facility fields and its related customer name.
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();

            facilityQuery = facilityQuery.Where(facility =>
                facility.FacilityName.Contains(searchTerm)
                || (facility.City != null && facility.City.Contains(searchTerm))
                || (facility.State != null && facility.State.Contains(searchTerm))
                || (facility.Customer != null
                    && facility.Customer.CustomerName.Contains(searchTerm)));
        }

        var facilities = await facilityQuery
            .OrderBy(facility => facility.FacilityName)
            .ToListAsync();

        ViewBag.SearchTerm = searchTerm;
        return View(facilities);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCustomers();
        return View("Edit", new Facility());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var facility = await db.Facilities.FindAsync(id);
        if (facility is null)
        {
            return NotFound();
        }

        await LoadCustomers(facility.CustomerId);
        return View(facility);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Facility facility)
    {
        if (!ModelState.IsValid)
        {
            await LoadCustomers(facility.CustomerId);
            return View("Edit", facility);
        }

        if (facility.FacilityId == 0)
        {
            db.Add(facility);
        }
        else
        {
            db.Update(facility);
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "Facility saved.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var facility = await db.Facilities.FindAsync(id);
        if (facility is not null)
        {
            db.Remove(facility);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCustomers(int? selectedId = null)
    {
        var customers = await db.Customers
            .OrderBy(customer => customer.CustomerName)
            .ToListAsync();

        ViewBag.Customers = new SelectList(
            customers,
            "CustomerId",
            "CustomerName",
            selectedId);
    }
}
