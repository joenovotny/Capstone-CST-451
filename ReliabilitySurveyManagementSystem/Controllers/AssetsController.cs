using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Mvc.Rendering; using Microsoft.EntityFrameworkCore; using ReliabilitySurveyManagementSystem.Data; using ReliabilitySurveyManagementSystem.Models;
namespace ReliabilitySurveyManagementSystem.Controllers;
[Authorize] public class AssetsController(ApplicationDbContext db):Controller
{
 public async Task<IActionResult>Index()=>View(await db.Assets.Include(x=>x.Facility).OrderBy(x=>x.AssetName).ToListAsync());
 async Task Choices(int? id=null)=>ViewBag.Facilities=new SelectList(await db.Facilities.OrderBy(x=>x.FacilityName).ToListAsync(),"FacilityId","FacilityName",id);
 public async Task<IActionResult>Create(){await Choices();return View("Edit",new Asset());}public async Task<IActionResult>Edit(int id){var x=await db.Assets.FindAsync(id);if(x==null)return NotFound();await Choices(x.FacilityId);return View(x);}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Save(Asset x){if(!ModelState.IsValid){await Choices(x.FacilityId);return View("Edit",x);}if(x.AssetId==0)db.Add(x);else db.Update(x);await db.SaveChangesAsync();TempData["Success"]="Asset saved.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Administrator"),HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Delete(int id){var x=await db.Assets.FindAsync(id);if(x!=null){db.Remove(x);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}
