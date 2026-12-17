using GymSystem.Entites;
using GymSystem.Repositories.Classes;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.PlanView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace GymSystem.Controllers
{
    public class PlanController : Controller
    {
       
        private readonly IPlanServices _planServices;

        public PlanController(IPlanServices planServices)
        {
           
            _planServices = planServices;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planServices.GetAllPlanAsync(ct);
           
            return View(plans);

        }
        [Authorize(Roles ="SuperAdmin")]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await _planServices.GetPlanToUpdateAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Can't Edit This Plan";
                    return RedirectToAction(nameof(Index));
            }
           
            
            return View(result);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit([FromRoute]int id ,UpdatedPlanViewModel UpdatedPlan,CancellationToken ct )
        {
            if(!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }

            var result = await _planServices.UpdatePlanAsync(id,UpdatedPlan, ct);
            if(!result)
            {
                ModelState.AddModelError("", "Failed To Update This Plan");
                return View(UpdatedPlan);
            }
            TempData["SuccessMessage"] = "Plan Update Successfully";
            return RedirectToAction(nameof(Index));

            
        }
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ToggleStatus (int id ,CancellationToken ct)
        {
            var result = await _planServices.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed To Change Plan Status ";
            return RedirectToAction(nameof(Index));



        }
    }
}
