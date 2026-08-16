using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using ReliabilitySurveyManagementSystem.Data; using ReliabilitySurveyManagementSystem.Models; using ReliabilitySurveyManagementSystem.ViewModels;
namespace ReliabilitySurveyManagementSystem.Controllers;
[Authorize] public class CustomersController(ApplicationDbContext db) : Controller
{
 public async Task<IActionResult> Index()=>View(await db.Customers.OrderBy(x=>x.CustomerName).ToListAsync());
 public IActionResult Create()=>View("Edit",new Customer());
 public IActionResult Setup()=>View(new CustomerSetupViewModel());
 [HttpPost,ValidateAntiForgeryToken]
 public async Task<IActionResult>Setup(CustomerSetupViewModel model)
 {

  foreach(var key in ModelState.Keys.Where(x=>x.Contains(".Customer")||x.Contains(".Assets")||x.Contains(".Surveys")).ToList())ModelState.Remove(key);
  if(model.Facilities.Count==0)ModelState.AddModelError(nameof(model.Facilities),"Add at least one facility for the customer.");
  if(!ModelState.IsValid)return View(model);

  foreach(var entry in model.Facilities)
  {
   foreach(var asset in entry.Assets)entry.Facility.Assets.Add(asset);
   model.Customer.Facilities.Add(entry.Facility);
  }
  db.Customers.Add(model.Customer);
  await db.SaveChangesAsync();
  TempData["Success"]=$"{model.Customer.CustomerName} and {model.Facilities.Count} facility record(s) were saved.";
  return RedirectToAction(nameof(Index));
 }
 public async Task<IActionResult> Edit(int id)=>View(await db.Customers.FindAsync(id)??new Customer());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Save(Customer item){if(!ModelState.IsValid)return View("Edit",item); if(item.CustomerId==0)db.Add(item);else db.Update(item);await db.SaveChangesAsync();TempData["Success"]="Customer saved.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Administrator"),HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var x=await db.Customers.FindAsync(id);if(x!=null){db.Remove(x);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}
