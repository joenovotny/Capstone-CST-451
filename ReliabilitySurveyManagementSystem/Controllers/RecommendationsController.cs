using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using Microsoft.AspNetCore.Mvc.Rendering;using Microsoft.EntityFrameworkCore;using ReliabilitySurveyManagementSystem.Data;using ReliabilitySurveyManagementSystem.Models;
namespace ReliabilitySurveyManagementSystem.Controllers;
[Authorize]public class RecommendationsController(ApplicationDbContext db):Controller
{
 public async Task<IActionResult>Index()=>View(await db.Recommendations.Include(x=>x.Finding).ThenInclude(x=>x!.Asset).OrderBy(x=>x.Status).ThenBy(x=>x.Priority).ToListAsync());
 async Task Choices(int id=0)=>ViewBag.Findings=new SelectList((await db.Findings.Include(x=>x.Asset).ToListAsync()).Select(x=>new{ x.FindingId,Name=$"#{x.FindingId} - {x.Asset?.AssetName}"}),"FindingId","Name",id);
 public async Task<IActionResult>Create(int? findingId){await Choices(findingId??0);return View("Edit",new Recommendation{FindingId=findingId??0});}public async Task<IActionResult>Edit(int id){var x=await db.Recommendations.FindAsync(id);if(x==null)return NotFound();await Choices(x.FindingId);return View(x);}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Save(Recommendation x){if(!ModelState.IsValid){await Choices(x.FindingId);return View("Edit",x);}if(x.RecommendationId==0)db.Add(x);else db.Update(x);await db.SaveChangesAsync();TempData["Success"]="Recommendation saved.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Administrator"),HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Delete(int id){var x=await db.Recommendations.FindAsync(id);if(x!=null){db.Remove(x);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}
