using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.MembershipView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystem.Controllers
{
    [Authorize]
    public class MemberShipController : Controller
    {
        private readonly IMembershipServices _memberShipServices;

        public MemberShipController(IMembershipServices memberShipServices)
        {
            _memberShipServices = memberShipServices;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _memberShipServices.GetAllMembershipAsync(ct);
            return View(memberships);
        }

        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownListAsync(ct);
            return View(new CreateMembershipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Now });
        }

        private async Task PopulateDropDownListAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _memberShipServices.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberShipServices.GetPlansForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result =  await _memberShipServices.CreateMemberShipAsync(model, ct);
                if(result)
                {
                    TempData["successMessage"] = "MemberShip Created SuccessFully";
                   return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed TO Create MemberShip");

                
            }
            await PopulateDropDownListAsync(ct);
            return View(model);
        }
        
        

        [HttpPost]
        public async Task<IActionResult> Cancel(int id , CancellationToken ct)
        {
            var result = await _memberShipServices.CancelMemberShipAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "MemberShip Cancelled Successfully";
            }
            else
                TempData["ErrorMessage"] = "  Can't Cancelled MemberShip ";
            return RedirectToAction(nameof(Index));



        }


}

    }
