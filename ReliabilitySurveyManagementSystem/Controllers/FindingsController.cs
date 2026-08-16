using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using Microsoft.AspNetCore.Mvc.Rendering;using Microsoft.EntityFrameworkCore;using ReliabilitySurveyManagementSystem.Data;using ReliabilitySurveyManagementSystem.Models;
namespace ReliabilitySurveyManagementSystem.Controllers;
[Authorize]public class FindingsController(ApplicationDbContext db):Controller
{
 public async Task<IActionResult>Index()=>View(await db.Findings.Include(x=>x.Survey).Include(x=>x.Asset).OrderByDescending(x=>x.FindingId).ToListAsync());
 async Task Choices(Finding x){ViewBag.Surveys=new SelectList(await db.Surveys.OrderByDescending(s=>s.SurveyDate).ToListAsync(),"SurveyId","SurveyTitle",x.SurveyId);ViewBag.Assets=new SelectList(await db.Assets.OrderBy(a=>a.AssetName).ToListAsync(),"AssetId","AssetName",x.AssetId);}
 public async Task<IActionResult>Create(int? surveyId){var x=new Finding{SurveyId=surveyId??0};await Choices(x);return View("Edit",x);}public async Task<IActionResult>Edit(int id){var x=await db.Findings.FindAsync(id);if(x==null)return NotFound();await Choices(x);return View(x);}
 [HttpPost,ValidateAntiForgeryToken]
 public async Task<IActionResult>CreateAssetQuick(int surveyId,string assetName,string? assetType,string? manufacturer,string? modelNumber,string? serialNumber,string? assetCondition)
 {
  if(string.IsNullOrWhiteSpace(assetName))return BadRequest(new{message="Asset name is required."});
  var survey=await db.Surveys.AsNoTracking().SingleOrDefaultAsync(x=>x.SurveyId==surveyId);
  if(survey==null)return BadRequest(new{message="Select a survey before adding an asset."});
  var asset=new Asset{FacilityId=survey.FacilityId,AssetName=assetName.Trim(),AssetType=assetType?.Trim(),Manufacturer=manufacturer?.Trim(),ModelNumber=modelNumber?.Trim(),SerialNumber=serialNumber?.Trim(),AssetCondition=assetCondition};
  db.Assets.Add(asset);await db.SaveChangesAsync();
  return Json(new{assetId=asset.AssetId,assetName=asset.AssetName});
 }
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Save(Finding x){if(!ModelState.IsValid){await Choices(x);return View("Edit",x);}if(x.FindingId==0)db.Add(x);else db.Update(x);await db.SaveChangesAsync();TempData["Success"]="Finding saved.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Administrator"),HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Delete(int id){var x=await db.Findings.FindAsync(id);if(x!=null){db.Remove(x);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}
