using System.Security.Claims; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Mvc.Rendering; using Microsoft.EntityFrameworkCore; using ReliabilitySurveyManagementSystem.Data; using ReliabilitySurveyManagementSystem.Models;
namespace ReliabilitySurveyManagementSystem.Controllers;
[Authorize] public class SurveysController(ApplicationDbContext db):Controller
{
 public async Task<IActionResult>Index()=>View(await db.Surveys.Include(x=>x.Facility).Include(x=>x.User).OrderByDescending(x=>x.SurveyDate).ToListAsync());
 async Task Choices(int? id=null)=>ViewBag.Facilities=new SelectList(await db.Facilities.OrderBy(x=>x.FacilityName).ToListAsync(),"FacilityId","FacilityName",id);
 public async Task<IActionResult>Create(){await Choices();return View("Edit",new Survey());}public async Task<IActionResult>Edit(int id){var x=await db.Surveys.FindAsync(id);if(x==null)return NotFound();await Choices(x.FacilityId);return View(x);}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Save(Survey x){x.UserId=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);if(!ModelState.IsValid){await Choices(x.FacilityId);return View("Edit",x);}if(x.SurveyId==0)db.Add(x);else db.Update(x);await db.SaveChangesAsync();TempData["Success"]="Survey saved.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Administrator"),HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Delete(int id){var x=await db.Surveys.FindAsync(id);if(x!=null){db.Remove(x);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}
