using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.TrainerView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.CodeDom;

namespace GymSystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        public async Task<IActionResult> Index()
        {
            var result = await _trainerService.GetAllTrainerAsync();
            return View(result);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await _trainerService.GetTrainerDetails(id, ct);
            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainerView, CancellationToken ct)
        {
            var result = await _trainerService.CreateTrainerAsync(createTrainerView, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer created successfully.";
                return RedirectToAction("Index");
            }
            TempData["ErrorMessage"] = "Failed to create trainer.";
            return View(createTrainerView);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await _trainerService.GetTrainerForEditAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");

            }
            return View(result);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditTrainerViewModel editTrainerView, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(editTrainerView);
            }
            var result = await _trainerService.UpdateTrainerAsync(id, editTrainerView, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update trainer.";
                return View(editTrainerView);

            }
            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var Trainer = await _trainerService.GetTrainerDetails(id, ct);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                RedirectToAction("Index");
            }
            return View(Trainer);

        }

        [HttpPost]
        
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete trainer.";
            }
            return RedirectToAction("Index");


        }
        
        
            
      
        
       
    }
}
