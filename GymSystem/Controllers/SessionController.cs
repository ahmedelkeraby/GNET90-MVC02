using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.SessionView;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystem.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateTrainersAsync(ct);
            return View(new CreateSessionViewModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersAsync(ct);
                return View(model);
            }

            var created = await _sessionService.CreateSessionAsync(model, ct);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "Failed to create session. Check the trainer and dates.");
                await PopulateTrainersAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionForEditAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateTrainersAsync(ct);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditSessionViewModel model, CancellationToken ct)
        {
           

            if (!ModelState.IsValid)
            {
                await PopulateTrainersAsync(ct);
                return View(model);
            }

            var updated = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "Failed to update session. Check the trainer and dates.");
                await PopulateTrainersAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var deleted = await _sessionService.DeleteSessionAsync(id, ct);
            TempData[deleted ? "SuccessMessage" : "ErrorMessage"] =
                deleted ? "Session deleted successfully." : "Failed to delete session.";

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTrainersAsync(CancellationToken ct)
        {
            var trainers = await _sessionService.GetTrainerOptionsAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
    }
}
