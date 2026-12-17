using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.MemberView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace GymSystem.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberServices _memberServices;
        private readonly IAttachmentServices _attachmentServices;

        public MemberController(IMemberServices memberServices,IAttachmentServices attachmentServices)
        {
            _memberServices = memberServices;
            _attachmentServices = attachmentServices;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _memberServices.GetAllMemberAsync(ct);
            return View(result);
        }
        public async Task<IActionResult> Details(int id,CancellationToken ct)
        {
            var result = await _memberServices.GetMemberDetailedAsync(id, ct);
            if(result == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
        { 
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model , CancellationToken ct)
        {
            if(!ModelState.IsValid)
                return View(model);
            
            var result = await _memberServices.CreateMemberAsync(model, ct);
            if(!result)
            {
                ModelState.AddModelError("", "Failed to create member. Please check the details and try again.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully!";
            return RedirectToAction(nameof(Index));


        }
        public async Task<IActionResult> Edit(int id ,CancellationToken ct)
        {
            var result = await _memberServices.GetMemberToUpdate(id, ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdateMemberViewModel model ,CancellationToken ct )
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _memberServices.UpdateMemberAsync(id, model, ct);

            if (!result)
            { 
                ModelState.AddModelError("", "Failed to Update member. Please check the details and try again.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));


        }
        public async Task<IActionResult> DeleteAsync (int id , CancellationToken ct)
        {
            var member = await _memberServices.GetMemberDetailedAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id ,CancellationToken ct)
        {
            var result = await _memberServices.DeleteMemberAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            else
                TempData["ErrorMessage"] = "can't Delete This Member ";

            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> Picture (int id ,CancellationToken ct)
        {

            var photo = await _memberServices.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo))
                return NotFound();
            var file =  _attachmentServices.GetFile(photo, "MembersPictures");
            if (file is null)
               return NotFound();
            return File (file.Value.FileStream, file.Value.ContentType);
        }

    }
}
