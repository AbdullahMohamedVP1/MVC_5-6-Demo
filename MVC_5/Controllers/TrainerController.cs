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

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }
        #endregion

        #region Create [GET & POST]
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Trainer can not be created");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer created successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}