using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels.Sessions;

namespace MVC_Demo_S04.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }
        #endregion

        #region Create [GET & POST]
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadTrainersAsync(ct);
            return View(new CreateSessionViewModel
            {
                StartDate = DateTime.Now.AddHours(1),
                EndDate = DateTime.Now.AddHours(2)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersAsync(ct);
                return View(model);
            }

            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Session can not be created");
                await LoadTrainersAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session created successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        private async Task LoadTrainersAsync(CancellationToken ct)
        {
            var trainers = await _sessionService.GetTrainersForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
    }
}