using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.MemberView;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices _memberServices;

        public MemberController(IMemberServices memberServices)
        {
            _memberServices = memberServices;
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

    }
}
