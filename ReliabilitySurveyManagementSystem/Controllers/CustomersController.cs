using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReliabilitySurveyManagementSystem.Data;
using ReliabilitySurveyManagementSystem.Models;
using ReliabilitySurveyManagementSystem.ViewModels;

namespace ReliabilitySurveyManagementSystem.Controllers;

[Authorize]
public class CustomersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? searchTerm)
    {
        var customerQuery = db.Customers.AsQueryable();

        // Apply the filter only when the user entered a search value.
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();

            customerQuery = customerQuery.Where(customer =>
                customer.CustomerName.Contains(searchTerm)
                || (customer.Industry != null
                    && customer.Industry.Contains(searchTerm))
                || (customer.ContactName != null
                    && customer.ContactName.Contains(searchTerm))
                || (customer.ContactEmail != null
                    && customer.ContactEmail.Contains(searchTerm)));
        }

        var customers = await customerQuery
            .OrderBy(customer => customer.CustomerName)
            .ToListAsync();

        ViewBag.SearchTerm = searchTerm;
        return View(customers);
    }

    public IActionResult Create()
    {
        return View("Edit", new Customer());
    }

    public IActionResult Setup()
    {
        return View(new CustomerSetupViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Setup(CustomerSetupViewModel model)
    {
        // Navigation properties are built below and are not entered on the form.
        var nestedNavigationKeys = ModelState.Keys
            .Where(key => key.Contains(".Customer")
                || key.Contains(".Assets")
                || key.Contains(".Surveys"))
            .ToList();

        foreach (var key in nestedNavigationKeys)
        {
            ModelState.Remove(key);
        }

        if (model.Facilities.Count == 0)
        {
            ModelState.AddModelError(
                nameof(model.Facilities),
                "Add at least one facility for the customer.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Build the customer, facility, and asset relationships before saving once.
        foreach (var entry in model.Facilities)
        {
            foreach (var asset in entry.Assets)
            {
                entry.Facility.Assets.Add(asset);
            }

            model.Customer.Facilities.Add(entry.Facility);
        }

        db.Customers.Add(model.Customer);
        await db.SaveChangesAsync();

        TempData["Success"] =
            $"{model.Customer.CustomerName} and "
            + $"{model.Facilities.Count} facility record(s) were saved.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var customer = await db.Customers.FindAsync(id);
        return View(customer ?? new Customer());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Customer customer)
    {
        if (!ModelState.IsValid)
        {
            return View("Edit", customer);
        }

        if (customer.CustomerId == 0)
        {
            db.Add(customer);
        }
        else
        {
            db.Update(customer);
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "Customer saved.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer is not null)
        {
            db.Remove(customer);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
