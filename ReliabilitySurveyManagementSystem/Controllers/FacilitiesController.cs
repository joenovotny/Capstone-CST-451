using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Mvc.Rendering; using Microsoft.EntityFrameworkCore; using ReliabilitySurveyManagementSystem.Data; using ReliabilitySurveyManagementSystem.Models;
namespace ReliabilitySurveyManagementSystem.Controllers;
[Authorize] public class FacilitiesController(ApplicationDbContext db):Controller
{
 public async Task<IActionResult> Index()=>View(await db.Facilities.Include(x=>x.Customer).OrderBy(x=>x.FacilityName).ToListAsync());
 async Task Choices(int? id=null)=>ViewBag.Customers=new SelectList(await db.Customers.OrderBy(x=>x.CustomerName).ToListAsync(),"CustomerId","CustomerName",id);
 public async Task<IActionResult>Create(){await Choices();return View("Edit",new Facility());} public async Task<IActionResult>Edit(int id){var x=await db.Facilities.FindAsync(id);if(x==null)return NotFound();await Choices(x.CustomerId);return View(x);}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Save(Facility x){if(!ModelState.IsValid){await Choices(x.CustomerId);return View("Edit",x);}if(x.FacilityId==0)db.Add(x);else db.Update(x);await db.SaveChangesAsync();TempData["Success"]="Facility saved.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Administrator"),HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Delete(int id){var x=await db.Facilities.FindAsync(id);if(x!=null){db.Remove(x);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}
