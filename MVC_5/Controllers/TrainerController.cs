using Microsoft.AspNetCore.Mvc;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels.Trainers;

namespace MVC_Demo_S04.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _trainerService.GetAllTrainersAsync(ct));

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (model is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        #region Create
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            if (!await _trainerService.CreateTrainerAsync(model, ct))
            {
                ModelState.AddModelError("", "Trainer can not be created");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer created successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (model is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            if (!await _trainerService.UpdateTrainerAsync(id, model, ct))
            {
                ModelState.AddModelError("", "Trainer failed to be edited");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer edited successfully";
            return RedirectToAction(nameof(Details), new { id });
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (model is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // The Delete view posts to the action named "DeleteConfirmed"
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            if (await _trainerService.DeleteTrainerAsync(id, ct))
                TempData["SuccessMessage"] = "Trainer deleted successfully";
            else
                TempData["ErrorMessage"] = "Trainer can not be deleted";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}